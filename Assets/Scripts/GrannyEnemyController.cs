using UnityEngine;
using UnityEngine.Events;

public enum GrannyState { Attente, Transformation, Poursuite, Attaque, Retour }

/// <summary>
/// Ennemi principal. Deux phases :
///  1) Grand-mère humaine : reste dans sa chambre, inoffensive, regarde le joueur.
///  2) Après la dernière tâche (BF-20) : elle se transforme en monstre, voit le joueur (BF-16),
///     le poursuit dans un territoire élargi et déclenche le Game Over au contact (BF-19).
///
/// Hiérarchie attendue dans la scène :
///   GrannyEnemyController (ce script + Rigidbody kinematic)
///    ├─ Granny_Killer   (modèle humain, actif)
///    └─ Granny_Monster  (modèle monstre, DÉSACTIVÉ au départ, avec un Collider "Is Trigger")
/// (Code écrit avec l'aide de Claude, adapté par l'étudiante : voir autoévaluation.)
/// </summary>
public class GrannyEnemyController : MonoBehaviour
{
    [Header("Références (à glisser dans l'Inspector)")]
    [SerializeField] private Transform joueur;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform centreChambre;   // objet vide au milieu de la chambre

    [Header("Formes")]
    [SerializeField] private GameObject modeHumain;
    [SerializeField] private GameObject modeMonstre;
    [SerializeField] private Animator animatorHumain;
    [SerializeField] private Animator animatorMonstre;
    [SerializeField] private float dureeTransformation = 3f;
    public UnityEvent surTransformation;                // pour lumières, sons, objets qui tombent...

    [Header("Phase humaine")]
    [SerializeField] private float distanceRegard = 5f; // elle tourne vers le joueur s'il est proche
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
        // Références obligatoires : message précis, puis on désactive le script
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
        // Le collider peut être sur la racine ou sur le modèle du monstre (enfant, même inactif)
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
        if (GameRules.IsGameOver) return; // fin de partie : elle s'arrête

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

    // ---------- Collision (BF-19) ----------

    void OnTriggerEnter(Collider other)
    {
        VerifierContact(other);
    }

    // Si le joueur était déjà dans la zone pendant la transformation, on le détecte quand elle se termine
    void OnTriggerStay(Collider other)
    {
        VerifierContact(other);
    }

    private void VerifierContact(Collider other)
    {
        // Elle ne tue que sous forme de monstre, jamais pendant la transformation
        if (!estActive || etat == GrannyState.Transformation || etat == GrannyState.Attaque) return;

        if (other.CompareTag("Player"))
            Attaquer();
    }

    // ---------- API publique (appelée par GameManager) ----------

    /// <summary>BF-20 : appelée quand toutes les tâches sont terminées. Lance la transformation.</summary>
    public void Activer()
    {
        if (estActive) return;
        estActive = true;

        // Échange des modèles : humain -> monstre (même position, ce sont des enfants du même objet)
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
        surTransformation?.Invoke();
    }

    /// <summary>Vrai si le joueur est dans le cône de vision ET sans mur entre eux.</summary>
    public bool PeutVoirJoueur()
    {
        Vector3 yeux = transform.position + Vector3.up * hauteurYeux;
        Vector3 cible = joueur.position + Vector3.up * hauteurYeux;

        if (!GrannyVision.EstDansChampDeVision(yeux, transform.forward, cible,
                                                  distanceVision, angleVision))
            return false;

        // Mettre la grand-mère (et ses enfants) sur le layer "Ignore Raycast" pour qu'elle ne se bloque pas elle-même
        if (Physics.Linecast(yeux, cible, out RaycastHit hit))
            return hit.transform == joueur || hit.transform.IsChildOf(joueur);

        return true;
    }

    // ---------- Phase humaine ----------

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

    // ---------- Utilitaires ----------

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

    /// <summary>Tourne vers la cible et avance, sans jamais sortir de la laisse.</summary>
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

    // Visualisation dans l'éditeur : territoire (jaune), vision (rouge), regard humain (cyan)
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
