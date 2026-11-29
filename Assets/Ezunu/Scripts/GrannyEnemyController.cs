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
    [SerializeField] private ParticleSystem transformationEffect;
    public UnityEvent surTransformation;                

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

    private Animator animator;
    private GrannyState etat = GrannyState.Attente;
    private bool estActive = false;
    private float tempsSansVoir = 0f;
    private float minuteurTransformation = 0f;

    public GrannyState Etat => etat;
    public bool EstActive => estActive;

    void Start()
    {
        if (joueur == null || gameManager == null)
        {
            Debug.LogError("GrannyEnemyController : joueur ou gameManager non assigné.", this);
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

        if (centreChambre == null) centreChambre = transform;

        modeHumain.SetActive(true);
        modeMonstre.SetActive(false);
        animator = animatorHumain;
    }

    void Update()
    {
        if (GameRules.IsGameOver) return; 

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

    [ContextMenu("Test Activer")] 
    public void Activer()
    {
        Debug.Log("ACTIVER APPELE !");
        if (estActive) return;
        estActive = true;

        modeHumain.SetActive(false);
        modeMonstre.SetActive(true);
        animator = animatorMonstre;

        // Statistiques du monstre
        distanceVision = distanceVisionMonstre;
        angleVision = angleVisionMonstre;
        vitesseCourse = vitesseCourseMonstre;
        rayonLaisse = rayonLaisseMonstre;

        etat = GrannyState.Transformation;
        minuteurTransformation = dureeTransformation;
        DeclencherAnimation("Scream_trig");

        //effet 
        if (transformationEffect != null)
        {
            transformationEffect.Play();
        }
        else
        {
            Debug.LogError("GrannyEnemyController : transformationEffect non assigné.", this);
        }

        surTransformation?.Invoke();
    }

    public bool PeutVoirJoueur()
    {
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

    // ---------- États de la phase monstre ----------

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

        if (DistanceHorizontale(transform.position, centreChambre.position) < 0.3f)
        {
            ChangerEtat(GrannyState.Attente);
            return;
        }

        DeplacerVers(centreChambre.position);
    }

    private void Attaquer()
    {
        etat = GrannyState.Attaque;
        DeclencherAnimation("Attack_trig");
        gameManager.GameOver();
    }

    

    private void ChangerEtat(GrannyState nouvelEtat)
    {
        etat = nouvelEtat;
        tempsSansVoir = 0f;

        if (animator == null) return;
        animator.SetBool("Run_bool", nouvelEtat == GrannyState.Poursuite);
        animator.SetBool("Walk_bool", nouvelEtat == GrannyState.Retour);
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
        if (GrannyVision.EstDansLaisse(prochainePosition, centreChambre.position, rayonLaisse))
            transform.position = prochainePosition;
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
        Vector3 centre = centreChambre != null ? centreChambre.position : transform.position;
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
