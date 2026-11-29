using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public enum GrannyState { Attente, Transformation, Poursuite, Attaque, Retour }

public class GrannyEnemyController : MonoBehaviour
{
    [Header("Références principales")]
    [SerializeField] private Transform joueur;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform centreChambre;
    [SerializeField] private NavMeshAgent agent;

    [Header("Poursuite & FollowPlayer")]
    [SerializeField] private bool autoriserPoursuite = true;
    [SerializeField] private FollowPlayer followPlayer;
    [SerializeField] private float distanceAttaque = 1.6f;

    [Header("Comportement autour du Spawn")]
    [SerializeField] private bool bougerAutourDuSpawn = true;
    [SerializeField] private float rayonAutourSpawn = 4f;
    [SerializeField] private float vitesseDeplacement = 2f;
    [SerializeField] private float tempsEntreMouvements = 2f;

    [Header("Formes & Animations")]
    [SerializeField] private GameObject modeHumain;
    [SerializeField] private GameObject modeMonstre;
    [SerializeField] private Animator animatorHumain;
    [SerializeField] private Animator animatorMonstre;
    [SerializeField] private float dureeTransformation = 3f;
    public UnityEvent surTransformation;

    [Header("Phase humaine")]
    [SerializeField] private float distanceRegard = 5f;
    [SerializeField] private float vitesseRegard = 1.5f;

    [Header("Vision & Vitesses")]
    [SerializeField] private float distanceVision = 8f;
    [SerializeField] private float angleVision = 90f;
    [SerializeField] private float vitesseCourse = 3.5f;
    [SerializeField] private float distanceVisionMonstre = 14f;
    [SerializeField] private float angleVisionMonstre = 140f;
    [SerializeField] private float vitesseCourseMonstre = 5f;

    [Header("Réglages généraux")]
    [SerializeField] private float hauteurYeux = 1.6f;
    [SerializeField] private float vitesseRotation = 6f;
    [SerializeField] private float delaiPerteJoueur = 3f;

    private Animator animator;
    private GrannyState etat = GrannyState.Attente;
    private bool estActive = false;
    private float tempsSansVoir = 0f;
    private float minuteurTransformation = 0f;
    private float minuteurMouvement = 0f;
    private Vector3 cibleActuelle;
    private bool aCibleActive = false;
    private bool attaqueDeclenchee = false;

    public GrannyState Etat => etat;
    public bool EstActive => estActive;

    private Transform PointAncrage => spawnPoint != null ? spawnPoint : (centreChambre != null ? centreChambre : transform);

    void Start()
    {
        if (joueur == null || gameManager == null)
        {
            Debug.LogError("GrannyEnemyController : joueur ou gameManager manquant.", this);
            enabled = false;
            return;
        }
        if (modeHumain == null || modeMonstre == null)
        {
            Debug.LogError("GrannyEnemyController : modeHumain ou modeMonstre manquant.", this);
            enabled = false;
            return;
        }
        if (GetComponentInChildren<Collider>(true) == null)
        {
            Debug.LogError("GrannyEnemyController : aucun Collider trouvé sur l'ennemi ou ses enfants.", this);
            enabled = false;
            return;
        }

        if (centreChambre == null) centreChambre = PointAncrage;
        if (followPlayer == null) followPlayer = GetComponentInChildren<FollowPlayer>(true);
        if (agent == null) agent = GetComponentInChildren<NavMeshAgent>(true);

        if (followPlayer != null && followPlayer.player == null)
            followPlayer.player = joueur;

        modeHumain.SetActive(true);
        modeMonstre.SetActive(false);
        animator = animatorHumain;
        cibleActuelle = PointAncrage.position;

        SetFollowPlayerActive(false);
        ChangerEtat(GrannyState.Attente);
    }

    void Update()
    {
        if (GameRules.IsGameOver)
        {
            SetFollowPlayerActive(false);
            StopAgent(true);
            MettreAJourVitesseAnimator();
            return;
        }

        if (!estActive)
        {
            SetFollowPlayerActive(false);
            RegarderJoueurSiProche();
            if (bougerAutourDuSpawn)
                DeplacerAutourDuSpawn();
            else
                StopAgent(true);
            MettreAJourVitesseAnimator();
            return;
        }

        switch (etat)
        {
            case GrannyState.Transformation:
                MettreAJourTransformation();
                break;
            case GrannyState.Attente:
                MettreAJourAttente();
                break;
            case GrannyState.Poursuite:
                MettreAJourPoursuite();
                break;
            case GrannyState.Attaque:
                StopAgent(true);
                TournerVers(joueur.position, vitesseRotation);
                break;
            case GrannyState.Retour:
                MettreAJourRetour();
                break;
        }

        MettreAJourVitesseAnimator();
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
        if (etat == GrannyState.Transformation || etat == GrannyState.Attaque || attaqueDeclenchee) return;

        if (other.CompareTag("Player"))
            Attaquer();
    }

    public void Activer()
    {
        if (estActive) return;
        estActive = true;
        aCibleActive = false;

        modeHumain.SetActive(false);
        modeMonstre.SetActive(true);
        animator = animatorMonstre;

        if (agent == null) agent = GetComponentInChildren<NavMeshAgent>(true);
        if (followPlayer == null) followPlayer = GetComponentInChildren<FollowPlayer>(true);
        if (followPlayer != null && followPlayer.player == null)
            followPlayer.player = joueur;

        distanceVision = distanceVisionMonstre;
        angleVision = angleVisionMonstre;
        vitesseCourse = vitesseCourseMonstre;

        SetFollowPlayerActive(false);
        StopAgent(true);
        etat = GrannyState.Transformation;
        minuteurTransformation = dureeTransformation;

        SetAnimatorBoolSafe("Run_bool", false);
        SetAnimatorBoolSafe("Walk_bool", false);

        DeclencherAnimation("Scream_trig");
        surTransformation?.Invoke();
    }

    public bool PeutVoirJoueur()
    {
        if (!autoriserPoursuite || joueur == null) return false;

        Vector3 yeux = transform.position + Vector3.up * hauteurYeux;
        Vector3 cible = joueur.position + Vector3.up * hauteurYeux;

        if (!GrannyVision.EstDansChampDeVision(yeux, transform.forward, cible, distanceVision, angleVision))
            return false;

        float distance = Vector3.Distance(yeux, cible);
        Vector3 direction = (cible - yeux).normalized;

        if (Physics.Raycast(yeux, direction, out RaycastHit hit, distance))
            return hit.transform == joueur || hit.transform.IsChildOf(joueur);

        return true;
    }

    private void RegarderJoueurSiProche()
    {
        if (DistanceHorizontale(transform.position, joueur.position) > distanceRegard) return;
        TournerVers(joueur.position, vitesseRegard);
    }

    private void DeplacerAutourDuSpawn()
    {
        if (!aCibleActive)
        {
            StopAgent(true);
            minuteurMouvement -= Time.deltaTime;
            SetAnimatorBoolSafe("Walk_bool", false);

            if (minuteurMouvement <= 0f)
            {
                Vector2 cercle = Random.insideUnitCircle * rayonAutourSpawn;
                Vector3 basePos = PointAncrage.position;
                Vector3 brute = new Vector3(basePos.x + cercle.x, transform.position.y, basePos.z + cercle.y);

                if (agent != null && agent.isOnNavMesh && NavMesh.SamplePosition(brute, out NavMeshHit navHit, 2f, NavMesh.AllAreas))
                    cibleActuelle = navHit.position;
                else
                    cibleActuelle = brute;

                aCibleActive = true;
            }
            return;
        }

        SetAnimatorBoolSafe("Walk_bool", true);

        if (DistanceHorizontale(transform.position, cibleActuelle) <= 0.35f)
        {
            aCibleActive = false;
            minuteurMouvement = tempsEntreMouvements;
            StopAgent(true);
            SetAnimatorBoolSafe("Walk_bool", false);
            return;
        }

        DeplacerVers(cibleActuelle, vitesseDeplacement);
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
        {
            ChangerEtat(GrannyState.Poursuite);
            return;
        }

        if (bougerAutourDuSpawn)
            DeplacerAutourDuSpawn();
        else
        {
            StopAgent(true);
            SetAnimatorBoolSafe("Walk_bool", false);
        }
    }

    private void MettreAJourPoursuite()
    {
        if (!autoriserPoursuite)
        {
            ChangerEtat(GrannyState.Attente);
            return;
        }

        if (PeutVoirJoueur())
            tempsSansVoir = 0f;
        else
            tempsSansVoir += Time.deltaTime;

        if (tempsSansVoir >= delaiPerteJoueur)
        {
            ChangerEtat(GrannyState.Retour);
            return;
        }

        if (DistanceHorizontale(transform.position, joueur.position) <= distanceAttaque)
        {
            Attaquer();
            return;
        }

        if (agent != null && agent.enabled && agent.isOnNavMesh)
            agent.speed = vitesseCourse;

        if (followPlayer == null)
            DeplacerVers(joueur.position, vitesseCourse);
    }

    private void MettreAJourRetour()
    {
        if (PeutVoirJoueur())
        {
            ChangerEtat(GrannyState.Poursuite);
            return;
        }

        Vector3 retourCible = PointAncrage.position;
        if (DistanceHorizontale(transform.position, retourCible) < 0.4f)
        {
            StopAgent(true);
            ChangerEtat(GrannyState.Attente);
            return;
        }

        DeplacerVers(retourCible, vitesseCourse);
    }

    private void Attaquer()
    {
        if (attaqueDeclenchee) return;
        attaqueDeclenchee = true;

        SetFollowPlayerActive(false);
        StopAgent(true);
        ChangerEtat(GrannyState.Attaque);
        TournerVers(joueur.position, vitesseRotation * 2f);
        DeclencherAnimation("Attack_trig");
        gameManager.GameOver();
    }

    private void ChangerEtat(GrannyState nouvelEtat)
    {
        etat = nouvelEtat;
        tempsSansVoir = 0f;

        bool enPoursuite = (nouvelEtat == GrannyState.Poursuite);
        SetFollowPlayerActive(enPoursuite);

        SetAnimatorBoolSafe("Run_bool", enPoursuite);
        SetAnimatorBoolSafe("Walk_bool", nouvelEtat == GrannyState.Retour);
    }

    private void SetFollowPlayerActive(bool actif)
    {
        if (followPlayer == null) return;

        if (actif)
        {
            if (followPlayer.player == null)
                followPlayer.player = joueur;
            followPlayer.enabled = true;
        }
        else if (followPlayer.enabled)
        {
            followPlayer.enabled = false;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
                agent.updateRotation = true;
        }
    }

    private void StopAgent(bool stop)
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh)
            agent.isStopped = stop;
    }

    private void MettreAJourVitesseAnimator()
    {
        if (animator == null) return;
        if (HasParameter(animator, "Speed"))
        {
            float speed = (agent != null && agent.enabled && agent.isOnNavMesh) ? agent.velocity.magnitude : 0f;
            animator.SetFloat("Speed", speed);
        }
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
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.updateRotation = true;
            agent.speed = vitesse;
            agent.SetDestination(cible);
            return;
        }

        TournerVers(cible, vitesseRotation);

        Vector3 direction = cible - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        transform.position += direction.normalized * vitesse * Time.deltaTime;
    }

    private void DeclencherAnimation(string nomTrigger)
    {
        if (animator == null) return;
        if (HasParameter(animator, nomTrigger))
            animator.SetTrigger(nomTrigger);
    }

    private void SetAnimatorBoolSafe(string paramName, bool value)
    {
        if (animator == null) return;
        if (HasParameter(animator, paramName))
            animator.SetBool(paramName, value);
    }

    private bool HasParameter(Animator anim, string paramName)
    {
        if (anim == null || string.IsNullOrEmpty(paramName)) return false;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name == paramName) return true;
        }
        return false;
    }

    private static float DistanceHorizontale(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }

    void OnDrawGizmosSelected()
    {
        Vector3 centre = PointAncrage.position;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(centre, rayonAutourSpawn);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, distanceRegard);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanceVision);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, distanceAttaque);
    }
}