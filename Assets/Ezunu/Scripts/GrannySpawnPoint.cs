using System.ComponentModel.Design;
using UnityEngine;
using UnityEngine.Events;

public class GrannySpawnPoint : MonoBehaviour
{
    [Header("Références (à glisser dans l'Inspector)")]
    [SerializeField] private GameObject modeleAssis;    
    [SerializeField] private Camera cameraJoueur;       
    [SerializeField] private GameManager gameManager;

    [Header("Fréquence")]
    [SerializeField, Range(0f, 1f)] private float chanceDeBase = 0.3f;
    [SerializeField, Range(0f, 1f)] private float chanceParTache = 0.1f;
    [SerializeField] private float delaiEntreApparitions = 20f; 

    [Header("Durée")]
    [SerializeField] private float tempsPourEtreVue = 1f;      
    [SerializeField] private float dureeMax = 20f;             

    [Header("Événements (sons, lumières... avec Naomi et Markel)")]
    public UnityEvent surApparition;
    public UnityEvent surDisparition;

    private bool joueurDansZone = false;
    private bool apparitionPrevue = false; 
    private bool estApparue = false;
    private bool aEteVue = false;
    private float tempsVu = 0f;
    private float tempsDepuisApparition = 0f;
    private float minuteurRecharge = 0f;

    void Start()
    {
        if (modeleAssis == null || cameraJoueur == null || gameManager == null)
        {
            Debug.LogError("GrannySpawnPoint : modeleAssis, cameraJoueur ou gameManager non assigné.", this);
            enabled = false;
            return;
        }
        modeleAssis.SetActive(false);
    }

    void Update()
    {
        if (GameRules.IsGameOver) return; 

        if (minuteurRecharge > 0f) minuteurRecharge -= Time.deltaTime;

      
        if (gameManager.tachesFinis()) 
        {
            if (estApparue) Disparaitre();
            return;
        }

        if (!estApparue)
        {
           
            if (apparitionPrevue && joueurDansZone && !EstDansLaVue())
                Apparaitre();
            return;
        }

        tempsDepuisApparition += Time.deltaTime;
        bool visible = EstDansLaVue();

        if (visible)
        {
            tempsVu += Time.deltaTime;
            if (tempsVu >= tempsPourEtreVue) aEteVue = true;
        }

       
        if ((aEteVue && !visible) || !joueurDansZone || tempsDepuisApparition >= dureeMax)
            Disparaitre();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        joueurDansZone = true;

        if (estApparue || minuteurRecharge > 0f) return;

        float chance = chanceDeBase + chanceParTache * gameManager.TachesCompletes;
        apparitionPrevue = Random.value < chance;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        joueurDansZone = false;
        apparitionPrevue = false;
    }

    private void Apparaitre()
    {
        estApparue = true;
        aEteVue = false;
        tempsVu = 0f;
        tempsDepuisApparition = 0f;
        apparitionPrevue = false;
        modeleAssis.SetActive(true);
        surApparition?.Invoke();
    }

    private void Disparaitre()
    {
        estApparue = false;
        modeleAssis.SetActive(false);
        minuteurRecharge = delaiEntreApparitions;
        surDisparition?.Invoke();
    }

    private bool EstDansLaVue()
    {
        Vector3 pointVise = modeleAssis.transform.position + Vector3.up * 0.8f;
        Vector3 ecran = cameraJoueur.WorldToViewportPoint(pointVise);

        bool devant = ecran.z > 0f && ecran.x > 0f && ecran.x < 1f && ecran.y > 0f && ecran.y < 1f;
        if (!devant) return false;

        if (Physics.Linecast(cameraJoueur.transform.position, pointVise, out RaycastHit hit))
            return hit.transform.IsChildOf(modeleAssis.transform) || hit.transform.IsChildOf(transform);

        return true;
    }
}