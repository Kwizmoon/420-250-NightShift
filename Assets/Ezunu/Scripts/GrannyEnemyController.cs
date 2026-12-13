
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public enum GrannyState { Attente, Transformation, Poursuite, Attaque, Retour, Patrouille }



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
    [SerializeField] private AudioClip growl;
    [SerializeField] private float intervalGrowl = 15f;
    private float minuteurGrowl = 0f;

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
    [SerializeField] private AudioClip crawl;

    [Header("Commun")]
    [SerializeField] private float hauteurYeux = 1.6f;
    [SerializeField] private float vitesseRotation = 6f;
    [SerializeField] private float delaiPerteJoueur = 3f;

    [SerializeField] private NavMeshAgent agent;


    [Header("Patrouille")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float delaiAvantPatrouille = 3f;
    [SerializeField] private float vitessePatrouille = 2.2f;
    [SerializeField] private float patrolWaitTime = 5f;
    [SerializeField] private EcranRouge ecranRouge;
    [SerializeField] private AudioClip marcher;
    private int currentPatrolIndex;
    private bool isWaiting;
    private float minuteurCentre = 0f;

    private bool criPoursuite = false;

    [Header("Dialogue de détection")]
    [SerializeField] private GrannyDialogue grannyDialogue;
    [SerializeField] private int indexRepliqueDetection = 0;


    [Header("Attaque")]
    [SerializeField] private float dureeAnimationAttaque = 1.0f;
    [SerializeField] private float distanceMaxAttaque = 2.0f;
    [SerializeField] private AudioClip soundAttack;

    [Header("Volumes de déplacement")]
    [SerializeField, Range(0f, 5f)] private float volumeMarcher = 1f;
    [SerializeField, Range(0f, 5f)] private float volumeCrawl = 4f;

    private bool attaqueEnCours = false;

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
    [SerializeField] private float stopAtDistance = 0.5f;

    public GrannyState Etat => etat;
    public bool EstActive => estActive;
    public GameObject FormeHumaine => modeHumain;
    public GameObject FormeMonstre => modeMonstre;
    public Animator AnimatorMonstre => animatorMonstre;

    public UnityEvent surJoueurAttrape;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
       
    }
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

        if (FormeHumaine)
        {
            return;
        }
        else
        {
            GoToNextPatrol();
        }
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

        if (Input.GetKeyDown(KeyCode.T) && !estActive)
        {
            Activer();
            
        }
        if (!estActive)
        {
            RegarderJoueurSiProche();
            return;
        }

        switch (etat)
        {
            case GrannyState.Transformation: MettreAJourTransformation(); break;
            case GrannyState.Attente: MettreAJourAttente(); break;
            case GrannyState.Patrouille: MettreAJourPatrouille(); break;
            case GrannyState.Poursuite: MettreAJourPoursuite(); break;
            case GrannyState.Retour: MettreAJourRetour(); break;
        }

        UpdateAnimations();
        UpdateMovementSound();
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
        if (!estActive || etat == GrannyState.Transformation || etat == GrannyState.Attaque || attaqueEnCours)
            return;

        if (other.CompareTag("Player"))
            StartCoroutine(SequenceAttaque());
    }

    private IEnumerator SequenceAttaque()
    {
        attaqueEnCours = true;
        ChangerEtat(GrannyState.Attaque);

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }

        // Plus d'animation d'attaque : le jumpscare prend le relais
        surJoueurAttrape?.Invoke();
        yield break;
    }

    private IEnumerator JouerSonAttaqueAvecDelai(float delai)
    {
        yield return new WaitForSeconds(delai);

        if (sourceSon != null && soundAttack != null)
            sourceSon.PlayOneShot(soundAttack);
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

        if (Physics.Linecast(yeux, cible, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
        {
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

    private void MettreAJourTransformation()
    {
        minuteurTransformation -= Time.deltaTime;
        if (minuteurTransformation <= 0f)
        {
            if(patrolPoints != null && patrolPoints.Length > 0)
            {
                ChangerEtat(GrannyState.Patrouille);
                if(agent != null && agent.isOnNavMesh)
                {
                    agent.isStopped = false;
                    agent.speed = vitesseCourse;
                }
                GoToNextPatrol();
            }
            else
            {
                ChangerEtat(GrannyState.Attente);
            }
        }
            
    }

    private void MettreAJourAttente()
    {
        if (PeutVoirJoueur())
            DeclencherDetectionJoueur();
    }

    private void MettreAJourPoursuite()
    {
        bool joueurVisible = PeutVoirJoueur();
        bool joueurDansLaisse = GrannyVision.EstDansLaisse(joueur.position, PositionCentre, rayonLaisse);

        if (joueurVisible && joueurDansLaisse)
            tempsSansVoir = 0f;
        else
            tempsSansVoir += Time.deltaTime;

        if (tempsSansVoir >= delaiPerteJoueur || (!joueurDansLaisse && !joueurVisible))
        {
            ChangerEtat(GrannyState.Retour);
            return;
        }

        DeplacerVers(joueur.position);
    }

    // Dans MettreAJourRetour() :
    private void MettreAJourRetour()
    {
        if (PeutVoirJoueur())
        {
            DeclencherDetectionJoueur();
            return;
        }

        if (DistanceHorizontale(transform.position, PositionCentre) > 0.4f)
        {
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.speed = vitesseCourse;
            }
            DeplacerVers(PositionCentre);
            return;
        }

        // Arrivé à CentreChambre : on arrête et on attend quelques secondes avant Patrol()
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }

        minuteurCentre += Time.deltaTime;
        if (minuteurCentre >= delaiAvantPatrouille)
        {
            minuteurCentre = 0f;
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.speed = vitessePatrouille;
            }
            ChangerEtat(GrannyState.Patrouille);
            GoToNextPatrol();
        }
    }

    private void MettreAJourPatrouille()
    {
        if (PeutVoirJoueur())
        {
            DeclencherDetectionJoueur();
            return;
        }
        minuteurGrowl += Time.deltaTime;
        if (minuteurGrowl >= intervalGrowl)
        {
            minuteurGrowl = 0f;
            if (sourceSon != null && growl != null)
                sourceSon.PlayOneShot(growl, 0.2f);
        }

        Patrol();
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

        if (nouvelEtat != GrannyState.Patrouille)
            minuteurGrowl = 0f;

        if (nouvelEtat != GrannyState.Poursuite)
            criPoursuite = false;

        if (animator == null)
            animator = modeMonstre.activeSelf ? animatorMonstre : animatorHumain;

        if (animator == null) return;

        bool estEnCourse = nouvelEtat == GrannyState.Poursuite;
        bool estEnMarche = nouvelEtat == GrannyState.Retour || nouvelEtat == GrannyState.Patrouille;

        animator.SetBool(course, estEnCourse);
        animator.SetBool(marche, estEnMarche);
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
        Vector3 destination = cible;

        if (!GrannyVision.EstDansLaisse(destination, PositionCentre, rayonLaisse))
        {
            Vector3 dirLaisse = destination - PositionCentre;
            dirLaisse.y = 0f;
            if (dirLaisse.sqrMagnitude > 0.0001f)
                destination = PositionCentre + dirLaisse.normalized * rayonLaisse;
        }

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.speed = vitesseCourse;
            agent.updatePosition = true;
            agent.updateRotation = true;
            agent.SetDestination(destination);
            return;
        }

        // Secours si aucun NavMeshAgent actif n'est présent
        TournerVers(destination, vitesseRotation);
        Vector3 direction = transform.forward;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;
        direction.Normalize();

        Vector3 prochainePosition = transform.position + direction * vitesseCourse * Time.deltaTime;
        prochainePosition.y = transform.position.y;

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

        if (joueur != null)
        {
            Vector3 yeux = transform.position + Vector3.up * hauteurYeux;
            Vector3 cible = joueur.position + Vector3.up * hauteurYeux;
            Gizmos.color = (Application.isPlaying && PeutVoirJoueur()) ? Color.green : Color.red;
            Gizmos.DrawLine(yeux, cible);
        }
    }

    private void Patrol()
    {
        if (isWaiting) return;
        if(!agent.pathPending && agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }

    private IEnumerator WaitAtPatrolPoint()
    {
        isWaiting = true;
        agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);
        agent.isStopped = false;
        GoToNextPatrol();
        isWaiting = false;
    }


    private void GoToNextPatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        for (int i = 0; i < patrolPoints.Length; i++)
        {
            int idx = (currentPatrolIndex + i) % patrolPoints.Length;
            Transform target = patrolPoints[idx];
            if (target != null)
            {
                currentPatrolIndex = (idx + 1) % patrolPoints.Length;
                if (agent != null && agent.enabled && agent.isOnNavMesh)
                {
                    agent.speed = vitessePatrouille;
                    agent.isStopped = false;
                    agent.SetDestination(target.position);
                }
                return;
            }
        }
    }

    private void UpdateAnimations()
    {
        if (animator == null)
            animator = modeMonstre.activeSelf ? animatorMonstre : animatorHumain;

        if (animator == null) return;

        bool agentBouge = agent != null && agent.enabled && agent.isOnNavMesh && !agent.isStopped && agent.velocity.sqrMagnitude > 0.05f;
        bool doitCourir = etat == GrannyState.Poursuite && agentBouge;
        bool doitMarcher = (etat == GrannyState.Patrouille || etat == GrannyState.Retour) && agentBouge;

        animator.SetBool(course, doitCourir);
        animator.SetBool(marche, doitMarcher);
    }

    private void DeclencherDetectionJoueur()
    {
        StopAllCoroutines();
        isWaiting = false;
        minuteurGrowl = 0f;
        minuteurCentre = 0f;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.speed = vitesseCourse;
        }

        ChangerEtat(GrannyState.Poursuite);
        ecranRouge?.Declencher();
        grannyDialogue?.AfficherRepliqueAleatoire();

        if (!criPoursuite)
        {
            criPoursuite = true;
            DeclencherAnimation(cri);
            JouerEffetsTransformation();
        }
    }

    private void UpdateMovementSound()
    {
        if (sourceSon == null)
        {
            return;
        }

        bool agentEnMouvement = agent != null && agent.enabled && agent.isOnNavMesh &&
                               !agent.isStopped && agent.velocity.sqrMagnitude > 0.05f;

        // Fallback if moving without an active NavMeshAgent
        bool sansAgentEnDeplacement = (agent == null || !agent.enabled || !agent.isOnNavMesh) &&
                                       (etat == GrannyState.Poursuite || etat == GrannyState.Patrouille || etat == GrannyState.Retour);

        bool estEnDeplacement = agentEnMouvement || sansAgentEnDeplacement;

        if (!estEnDeplacement)
        {
            if (sourceSon.loop && sourceSon.isPlaying)
            {
                sourceSon.Stop();
            }
            sourceSon.loop = false;
            return;
        }

        if (etat == GrannyState.Poursuite)
        {
            SetLoopingClip(crawl, volumeCrawl);
        }
        else if (etat == GrannyState.Patrouille)
        {
            SetLoopingClip(marcher, volumeMarcher);
        }
        else if (etat == GrannyState.Retour)
        {
            SetLoopingClip(marcher, volumeMarcher);
        }
    }

    private void SetLoopingClip(AudioClip targetClip, float targetVolume)
    {
        if (targetClip == null)
        {
            return;
        }

        sourceSon.loop = true;
        sourceSon.volume = targetVolume;

        if (sourceSon.clip != targetClip)
        {
            sourceSon.clip = targetClip;
            sourceSon.Play();
        }
        else if (!sourceSon.isPlaying)
        {
            sourceSon.Play();
        }
    }
}