using UnityEngine;
using UnityEngine.Events;

public class Door : MonoBehaviour
{
    [Header("Mouvement")]
    [SerializeField] private float angleOuverture = 90f;
    [SerializeField] private float vitesse = 120f;

    [Header("Référence (à glisser dans l'Inspector)")]
    [SerializeField] private GameManager gameManager;

    [Header("État")]
    [SerializeField] private bool estVerrouille = false;

    [Header("Sons (optionnels)")]
    [SerializeField] private AudioSource sonPorte;
    [SerializeField] private AudioClip sonOuverture;
    [SerializeField] private AudioClip sonFermeture;
    [SerializeField] private AudioClip sonVerrouille;

    [Header("Evenements (optionnels)")]
    public UnityEvent surOuverture;
    public UnityEvent surFermeture;

    private bool estOuverte = false;
    private bool ouvertureFatale = false;

    private Quaternion rotationFermee;
    private Quaternion rotationOuverte;
    public bool EstOuverte => estOuverte;
    public bool EstVerrouillee => estVerrouille;
    public bool OuvertureFatale => ouvertureFatale;

    void Start()
    {
        rotationFermee = transform.localRotation;
        rotationOuverte = rotationFermee * Quaternion.Euler(0f, angleOuverture, 0f);
    }

    void Update()
    {
        Quaternion cible = estOuverte ? rotationOuverte : rotationFermee;
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation, cible, vitesse * Time.deltaTime
            );
    }

    public void Basculer()
    {
        if (estOuverte) Fermer();
        else Ouvrir();
    }

    public void Ouvrir()
    {
        if (estOuverte) return;
        if(estVerrouille)
        {
            JouerSon(sonOuverture);
            surOuverture?.Invoke();
        }

        if(ouvertureFatale)
        {
            if (gameManager == null)
                Debug.LogError("Door : gameManager non assigné pour une porte fatale.", this);
            else
                gameManager.GameOver(); 
            
        }
    }

    public void Fermer()
    {
        if (!estOuverte) return;
        estOuverte = false;
        JouerSon(sonFermeture);
        surFermeture?.Invoke(); 
    }

    public void Verrouiller (bool verrouille)
    {
        estVerrouille = verrouille; 
    }

    public void DefinirOuvertureFatale(bool fatale)
    {
        ouvertureFatale = fatale; 
    }

    public void JouerSon (AudioClip clip)
    {
        if (sonPorte != null && clip != null)
            sonPorte.PlayOneShot(clip); 
    } 

}
