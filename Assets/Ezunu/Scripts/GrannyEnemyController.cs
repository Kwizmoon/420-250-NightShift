using UnityEngine;
using UnityEngine.Events;

public enum GrannyState { Attente, Transformation, Poursuite, Attaque, Retour }

public class GrannyEnemyController : MonoBehaviour
{
    [Header("Références (à glisser dans l'Inspector)")]
    [SerializeField] private Transform joueur;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform centreChambre;

    [Header("Formes")]
    [SerializeField] private GameObject modeHumain;
    [SerializeField] private GameObject modeMonstre;
    [SerializeField] private Animator animatorHumain;
    [SerializeField] private Animator animatorMonstre;
    [SerializeField] private float dureeTransformation = 3f;
    public UnityEvent surTransformation;

    [Header("Son de transformation (optionnel)")]
    [SerializeField] private AudioSource sourceSon;
    [SerializeField] private AudioClip sonCri;

    [Header("Phase humaine")]
    [SerializeField] private float distanceRegard = 5f;
    [SerializeField] private float vitesseRegard = 1.5f;

    [Header("Phase humaine : vision et déplacement")]
    [SerializeField] private float distanceVision = 8f;
    [SerializeField] private float angleVision = 90f;
    [SerializeField] private float vitesseCourse = 3.5f;
    [SerializeField] private float rayonLaisse = 6f;

    [Header("Phase monstre : vision et déplacement")]
    [SerializeField] private float distanceVisionMonstre = 12f;
    [SerializeField] private float angleVisionMonstre = 140f;
    [SerializeField] private float vitesseCourseMonstre = 5f;
    [SerializeField] private float rayonLaisseMonstre = 12f;

    [Header("Commun")]
    [SerializeField] private float hauteurYeux = 1.6f;
    [SerializeField] private float vitesseRotation = 6f;
    [SerializeField] private float delaiPerteJoueur = 3f;

    private const string cri = "Scream_trig";
    private const string attack = "Attack_trig";
    private const string course = "Run_bool";
    private const string marche = "Walk_bool";
    private Animator animator;
    private GrannyState etat = GrannyState.Attente;
    private bool estActive = false;
    private float tempsSansVoir = 0f;
    private float minuteurTransformation = 0f;
    private Vector3 positionDepart;

    public GrannyState Etat => etat;
    public bool EstActive => estActive;
    public GameObject FormeHumaine => modeHumain;
    public GameObject FormeMonstre => modeMonstre;
    public Animator AnimatorMonstre => animatorMonstre;
    void Start()
    {
        positionDepart = transform.position;
        CompleterReferencesManquantes();

        if (joueur == null || gameManager == null)
        {
            Debug.LogError("GrannyEnemyController : joueur ou gameManager introuvable (le tag ou gameManager)", this);
            enabled = false;
            return;
        }
        if (modeHumain == null || modeMonstre == null)
        {
            Debug.LogError("GrannyEnemyController : modeHumain ou modeMonstre non assigné.", this);
            enabled = false;
            return;
        }
        if (GetComponentInChildren<Collider>(true) == null)
        {
            Debug.LogError("GrannyEnemyController : il faut un Collider (Is Trigger) sur cet objet ou sur le modèle du monstre.", this);
            enabled = false;
            return;
        }

        AfficherForme(humaine: true);
    }

 
    public void Configurer(Transform nouveauJoueur, GameManager nouveauGameManager,
                           GameObject formeHumaine, GameObject formeMonstre, float duree)
    {
        joueur = nouveauJoueur;
        gameManager = nouveauGameManager;
        modeHumain = formeHumaine;
        modeMonstre = formeMonstre;
        dureeTransformation = duree;
    }

    private void CompleterReferencesManquantes()
    {
        
        if (joueur == null || !joueur.gameObject.scene.IsValid())
        {
            GameObject joueurScene = GameObject.FindWithTag("Player");
            joueur = joueurScene != null ? joueurScene.transform : null;
        }

        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (animatorHumain == null && modeHumain != null)
            animatorHumain = modeHumain.GetComponentInChildren<Animator>(true);
        if (animatorMonstre == null && modeMonstre != null)
            animatorMonstre = modeMonstre.GetComponentInChildren<Animator>(true);
    }

    private void AfficherForme(bool humaine)
    {
        modeHumain.SetActive(humaine);
        modeMonstre.SetActive(!humaine);
        animator = humaine ? animatorHumain : animatorMonstre;
    }

    void Update()
    {
        if (GameRules.IsGameOver) return;

        if (joueur == null) return;

        if (!estActive)
        {
            RegarderJoueurSiProche();
            return;
        }

        switch (etat)
        {
            case GrannyState.Transformation: MettreAJourTransformation(); break;
            case GrannyState.Attente: MettreAJourAttente(); break;
            case GrannyState.Poursuite: MettreAJourPoursuite(); break;
            case GrannyState.Retour: MettreAJourRetour(); break;
        }
    }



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
            Attaquer();
    }


    public void Activer()
    {
        if (estActive) return;
        CompleterReferencesManquantes(); 
        if (modeHumain == null || modeMonstre == null)
        {
            Debug.LogError("GrannyEnemyController : impossible de se transformer, formes non assignées.", this);
            return;
        }
        estActive = true;

        AfficherForme(humaine: false);
        AppliquerStatsMonstre();

        etat = GrannyState.Transformation;
        minuteurTransformation = dureeTransformation;
        DeclencherAnimation(cri);
        JouerEffetsTransformation();
        surTransformation?.Invoke();
    }

    private void AppliquerStatsMonstre()
    {
        distanceVision = distanceVisionMonstre;
        angleVision = angleVisionMonstre;
        vitesseCourse = vitesseCourseMonstre;
        rayonLaisse = rayonLaisseMonstre;
    }
    private void JouerEffetsTransformation()
    {
        if (sourceSon != null && sonCri != null) sourceSon.PlayOneShot(sonCri);
    }

    public bool PeutVoirJoueur()
    {
        if (joueur == null) return false;

        Vector3 yeux = transform.position + Vector3.up * hauteurYeux;
        Vector3 cible = joueur.position + Vector3.up * hauteurYeux;

        if (!GrannyVision.EstDansChampDeVision(yeux, transform.forward, cible,
                                                  distanceVision, angleVision))
            return false;

        if (Physics.Linecast(yeux, cible, out RaycastHit hit))
            return hit.transform == joueur || hit.transform.IsChildOf(joueur);

        return true;
    }

    private void RegarderJoueurSiProche()
    {
        if (DistanceHorizontale(transform.position, joueur.position) > distanceRegard) return;
        TournerVers(joueur.position, vitesseRegard);
    }

    private void MettreAJourTransformation()
    {
        minuteurTransformation -= Time.deltaTime;
        if (minuteurTransformation <= 0f)
            ChangerEtat(GrannyState.Attente);
    }

    private void MettreAJourAttente()
    {
        if (PeutVoirJoueur())
            ChangerEtat(GrannyState.Poursuite);
    }

    private void MettreAJourPoursuite()
    {
        if (PeutVoirJoueur()) tempsSansVoir = 0f;
        else tempsSansVoir += Time.deltaTime;

        if (tempsSansVoir >= delaiPerteJoueur)
        {
            ChangerEtat(GrannyState.Retour);
            return;
        }

        DeplacerVers(joueur.position);
    }

    private void MettreAJourRetour()
    {
        if (PeutVoirJoueur())
        {
            ChangerEtat(GrannyState.Poursuite);
            return;
        }

        if (DistanceHorizontale(transform.position, PositionCentre) < 0.3f)
        {
            ChangerEtat(GrannyState.Attente);
            return;
        }

        DeplacerVers(PositionCentre);
    }

    private void Attaquer()
    {
        etat = GrannyState.Attaque;
        DeclencherAnimation(attack);
        gameManager.GameOver();
    }
    private void ChangerEtat(GrannyState nouvelEtat)
    {
        etat = nouvelEtat;
        tempsSansVoir = 0f;

        if (animator == null) return;
        animator.SetBool(course, nouvelEtat == GrannyState.Poursuite);
        animator.SetBool(marche, nouvelEtat == GrannyState.Retour);
    }

    private void TournerVers(Vector3 cible, float vitesse)
    {
        Vector3 direction = cible - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion voulue = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, voulue, vitesse * Time.deltaTime);
    }

    private void DeplacerVers(Vector3 cible)
    {
        TournerVers(cible, vitesseRotation);

        Vector3 prochainePosition = transform.position + transform.forward * vitesseCourse * Time.deltaTime;
        if (GrannyVision.EstDansLaisse(prochainePosition, PositionCentre, rayonLaisse))
            transform.position = prochainePosition;
    }

    private void DeclencherAnimation(string nomTrigger)
    {
        if (animator != null) animator.SetTrigger(nomTrigger);
    }

    private Vector3 PositionCentre => centreChambre != null ? centreChambre.position : positionDepart;

    private static float DistanceHorizontale(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }
    void OnDrawGizmosSelected()
    {
        Vector3 centre = centreChambre != null ? centreChambre.position
                       : (Application.isPlaying ? positionDepart : transform.position);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(centre, rayonLaisse);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, distanceRegard);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanceVision);
        Vector3 gauche = Quaternion.Euler(0, -angleVision / 2f, 0) * transform.forward;
        Vector3 droite = Quaternion.Euler(0, angleVision / 2f, 0) * transform.forward;
        Gizmos.DrawRay(transform.position + Vector3.up * hauteurYeux, gauche * distanceVision);
        Gizmos.DrawRay(transform.position + Vector3.up * hauteurYeux, droite * distanceVision);
    }
}