using UnityEngine;
using UnityEngine.Events;

public enum GrannyState { Attente, Transformation, Recherche, Patrouille, Poursuite, Attaque }

public class GrannyEnemyController : MonoBehaviour
{
    [Header("Références (à glisser dans l'Inspector)")]
    [SerializeField] private Transform joueur;
    [SerializeField] private GameManager gameManager;

    [Header("Formes")]
    [SerializeField] private GameObject modeHumain;
    [SerializeField] private GameObject modeMonstre;
    [SerializeField] private Animator animatorHumain;
    [SerializeField] private Animator animatorMonstre;
    [SerializeField] private float dureeTransformation = 3f;
    [SerializeField] private ParticleSystem transformationEffect;
    public UnityEvent surTransformation;

    [Header("Phase humaine")]
    [SerializeField] private float distanceRegard = 5f;
    [SerializeField] private float vitesseRegard = 1.5f;

    [Header("Phase monstre : vision (BF-16)")]
    [SerializeField] private float distanceVisionMonstre = 12f;
    [SerializeField] private float angleVisionMonstre = 140f;
    [SerializeField] private float hauteurYeux = 1.6f;
    [SerializeField] private float delaiPerteJoueur = 3f;

    [Header("Phase monstre : déplacement")]
    [SerializeField] private float vitesseCourseMonstre = 5f;
    [SerializeField] private float vitessePatrouille = 2f;
    [SerializeField] private float vitesseRotation = 6f;
    [SerializeField] private float vitesseBalayage = 90f;

    [Header("Recherche et patrouille")]
    [SerializeField] private float dureeRecherche = 3f;
    [SerializeField] private float distanceArrivee = 1.5f;
    [SerializeField] private Transform[] pointsPatrouille;
    [SerializeField] private float rayonPatrouilleAuto = 10f;
    [SerializeField] private float pauseAuPoint = 2f;
    [SerializeField] private float distancePoint = 1f;

    [Header("Game Over (BF-19)")]
    [SerializeField] private float distanceAttaque = 1.2f;

    [Header("Test (éditeur seulement)")]
    [SerializeField] private KeyCode toucheTestTransformation = KeyCode.T;

    private Animator animator;
    private GrannyState etat = GrannyState.Attente;
    private bool estActive = false;
    private float tempsSansVoir = 0f;
    private float minuteurTransformation = 0f;
    private float minuteurRecherche = 0f;
    private float minuteurPause = 0f;
    private int indexPoint = 0;
    private Vector3 dernierePositionJoueur;
    private Vector3 pointDepart;
    private Vector3 destinationAuto;
    private bool aDestinationAuto = false;

    public GrannyState Etat => etat;
    public bool EstActive => estActive;

    void Start()
    {
        if (joueur == null)
        {
            Debug.LogError("GrannyEnemyController : joueur non assigné.", this);
            enabled = false;
            return;
        }
        if (modeHumain == null || modeMonstre == null)
        {
            Debug.LogError("GrannyEnemyController : modeHumain ou modeMonstre non assigné.", this);
            enabled = false;
            return;
        }
        if (gameManager == null)
        {
            Debug.LogWarning("GrannyEnemyController : gameManager non assigné, GameRules sera utilisé directement.", this);
        }

        pointDepart = transform.position;
        GameRules.IsGameOver = false;

        modeHumain.SetActive(true);
        modeMonstre.SetActive(false);
        animator = animatorHumain;

        Debug.Log("GrannyEnemyController : prête (touche T pour tester).", this);
    }

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(toucheTestTransformation))
        {
            Debug.Log("GrannyEnemyController : touche T pressée.", this);
            Activer();
        }
#endif

        if (GameRules.IsGameOver) return;

        if (!estActive)
        {
            RegarderJoueurSiProche();
            return;
        }

        switch (etat)
        {
            case GrannyState.Transformation: MettreAJourTransformation(); break;
            case GrannyState.Recherche: MettreAJourRecherche(); break;
            case GrannyState.Patrouille: MettreAJourPatrouille(); break;
            case GrannyState.Poursuite: MettreAJourPoursuite(); break;
        }
    }

    // BF-19 : contact par trigger (si un collider Is Trigger et un Rigidbody kinematic existent)
    void OnTriggerEnter(Collider other)
    {
        VerifierContact(other);
    }

    void OnTriggerStay(Collider other)
    {
        VerifierContact(other);
    }

    private void VerifierContact(Collider other)
    {
        if (!estActive || etat == GrannyState.Transformation || etat == GrannyState.Attaque) return;

        if (other.CompareTag("Player"))
        {
            Debug.Log("GrannyEnemyController : contact par trigger avec le joueur.", this);
            Attaquer();
        }
    }

    // BF-20 : appelée quand la dernière tâche est complétée
    [ContextMenu("Test Activer")]
    public void Activer()
    {
        if (estActive)
        {
            Debug.Log("GrannyEnemyController : Activer() ignorée, déjà transformée.", this);
            return;
        }
        estActive = true;
        Debug.Log("GrannyEnemyController : transformation lancée.", this);

        modeHumain.SetActive(false);
        modeMonstre.SetActive(true);
        animator = animatorMonstre != null ? animatorMonstre : animator;

        etat = GrannyState.Transformation;
        minuteurTransformation = dureeTransformation;
        DeclencherAnimation("Scream_trig");

        if (transformationEffect != null)
        {
            transformationEffect.Play();
            Debug.Log("GrannyEnemyController : effet de particules lancé.", this);
        }
        else
        {
            Debug.LogError("GrannyEnemyController : transformationEffect non assigné.", this);
        }

        surTransformation?.Invoke();
    }

    // BF-16 : le joueur est-il dans le champ visuel, sans obstacle entre les deux ?
    public bool PeutVoirJoueur()
    {
        Vector3 yeux = transform.position + Vector3.up * hauteurYeux;
        Vector3 cible = joueur.position + Vector3.up * hauteurYeux;

        if (!GrannyVision.EstDansChampDeVision(yeux, transform.forward, cible,
                                                  distanceVisionMonstre, angleVisionMonstre))
            return false;

        if (Physics.Linecast(yeux, cible, out RaycastHit hit))
        {
            // Le rayon peut toucher la grand-mère elle-même : on l'ignore
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                return true;

            return hit.transform == joueur || hit.transform.IsChildOf(joueur);
        }

        return true;
    }

    private void RegarderJoueurSiProche()
    {
        if (DistanceHorizontale(transform.position, joueur.position) > distanceRegard) return;
        TournerVers(joueur.position, vitesseRegard);
    }

    // ---------- États de la phase monstre ----------

    // 1) Il se transforme et crie
    private void MettreAJourTransformation()
    {
        minuteurTransformation -= Time.deltaTime;
        if (minuteurTransformation <= 0f)
        {
            // Il a entendu le cri : il cherche là où tu es
            dernierePositionJoueur = joueur.position;
            CommencerRecherche();
        }
    }

    private void CommencerRecherche()
    {
        minuteurRecherche = dureeRecherche;
        ChangerEtat(GrannyState.Recherche);
    }

    // 2) Il cherche : va à la dernière position connue, puis tourne sur lui-même
    private void MettreAJourRecherche()
    {
        if (PeutVoirJoueur())
        {
            ChangerEtat(GrannyState.Poursuite);
            return;
        }

        if (DistanceHorizontale(transform.position, dernierePositionJoueur) > distanceArrivee)
        {
            DeplacerVers(dernierePositionJoueur, vitessePatrouille);
            return;
        }

        transform.Rotate(0f, vitesseBalayage * Time.deltaTime, 0f);

        minuteurRecherche -= Time.deltaTime;
        if (minuteurRecherche <= 0f)
        {
            Debug.Log("GrannyEnemyController : recherche terminée, il patrouille.", this);
            minuteurPause = pauseAuPoint;
            ChangerEtat(GrannyState.Patrouille);
        }
    }

    // 3) Il patrouille (points placés, sinon destinations aléatoires)
    private void MettreAJourPatrouille()
    {
        if (PeutVoirJoueur())
        {
            ChangerEtat(GrannyState.Poursuite);
            return;
        }

        if (pointsPatrouille == null || pointsPatrouille.Length == 0)
        {
            PatrouilleAutomatique();
            return;
        }

        Transform cible = pointsPatrouille[indexPoint];
        if (cible == null)
        {
            Debug.LogError("GrannyEnemyController : un point de patrouille est vide.", this);
            enabled = false;
            return;
        }

        if (DistanceHorizontale(transform.position, cible.position) <= distancePoint)
        {
            minuteurPause -= Time.deltaTime;
            if (animator != null) animator.SetBool("Walk_bool", false);

            if (minuteurPause <= 0f)
            {
                indexPoint = (indexPoint + 1) % pointsPatrouille.Length;
                minuteurPause = pauseAuPoint;
                if (animator != null) animator.SetBool("Walk_bool", true);
            }
            return;
        }

        DeplacerVers(cible.position, vitessePatrouille);
    }

    private void PatrouilleAutomatique()
    {
        if (!aDestinationAuto)
        {
            Vector2 hasard = Random.insideUnitCircle * rayonPatrouilleAuto;
            destinationAuto = pointDepart + new Vector3(hasard.x, 0f, hasard.y);
            aDestinationAuto = true;
            if (animator != null) animator.SetBool("Walk_bool", true);
            Debug.Log("GrannyEnemyController : nouvelle destination de patrouille.", this);
        }

        if (DistanceHorizontale(transform.position, destinationAuto) <= distancePoint)
        {
            minuteurPause -= Time.deltaTime;
            if (animator != null) animator.SetBool("Walk_bool", false);

            if (minuteurPause <= 0f)
            {
                aDestinationAuto = false;
                minuteurPause = pauseAuPoint;
            }
            return;
        }

        DeplacerVers(destinationAuto, vitessePatrouille);
    }

    // 4) Il te voit : il te poursuit
    private void MettreAJourPoursuite()
    {
        if (PeutVoirJoueur())
        {
            tempsSansVoir = 0f;
            dernierePositionJoueur = joueur.position;
        }
        else
        {
            tempsSansVoir += Time.deltaTime;
        }

        // Il t'a perdu : il cherche à ta dernière position
        if (tempsSansVoir >= delaiPerteJoueur)
        {
            CommencerRecherche();
            return;
        }

        // 5) Il t'atteint : Game Over (BF-19)
        if (DistanceHorizontale(transform.position, joueur.position) <= distanceAttaque)
        {
            Debug.Log("GrannyEnemyController : contact par distance avec le joueur.", this);
            Attaquer();
            return;
        }

        DeplacerVers(joueur.position, vitesseCourseMonstre);
    }

    private void Attaquer()
    {
        etat = GrannyState.Attaque;
        Debug.Log("GrannyEnemyController : attaque, Game Over.", this);

        if (animator != null)
        {
            animator.SetBool("Run_bool", false);
            animator.SetBool("Walk_bool", false);
        }
        DeclencherAnimation("Attack_trig");

        if (gameManager != null) gameManager.GameOver();
        else GameRules.IsGameOver = true;
    }

    private void ChangerEtat(GrannyState nouvelEtat)
    {
        etat = nouvelEtat;
        tempsSansVoir = 0f;
        if (nouvelEtat == GrannyState.Patrouille) aDestinationAuto = false;
        Debug.Log("GrannyEnemyController : état -> " + nouvelEtat, this);

        if (animator == null) return;
        animator.SetBool("Run_bool", nouvelEtat == GrannyState.Poursuite);
        animator.SetBool("Walk_bool", nouvelEtat == GrannyState.Recherche
                                    || nouvelEtat == GrannyState.Patrouille);
    }

    private void TournerVers(Vector3 cible, float vitesse)
    {
        Vector3 direction = cible - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion voulue = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, voulue, vitesse * Time.deltaTime);
    }

    private void DeplacerVers(Vector3 cible, float vitesse)
    {
        TournerVers(cible, vitesseRotation);
        transform.position += transform.forward * vitesse * Time.deltaTime;
    }

    private void DeclencherAnimation(string nomTrigger)
    {
        if (animator != null) animator.SetTrigger(nomTrigger);
    }

    private static float DistanceHorizontale(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, distanceRegard);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanceVisionMonstre);
        Vector3 gauche = Quaternion.Euler(0, -angleVisionMonstre / 2f, 0) * transform.forward;
        Vector3 droite = Quaternion.Euler(0, angleVisionMonstre / 2f, 0) * transform.forward;
        Gizmos.DrawRay(transform.position + Vector3.up * hauteurYeux, gauche * distanceVisionMonstre);
        Gizmos.DrawRay(transform.position + Vector3.up * hauteurYeux, droite * distanceVisionMonstre);
    }
}