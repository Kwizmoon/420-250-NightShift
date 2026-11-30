using UnityEngine;
using UnityEngine.InputSystem;


public class ObjectDescription : MonoBehaviour
{

    public string nomObjet;
    public string description;
    public int idTache;

    public GameObject panneau;
    public TypewriterText typewriter;

    private bool joueurDansZone = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panneau.SetActive(false);
    }


    public void AfficherDescription()
    {
    
        panneau.SetActive(true);
        typewriter.AfficherTexte(description);
    
  
    }

    public void MasquerDescription()
    {
        panneau.SetActive(false);
    }

    void OnDisable()
    {
        joueurDansZone = false;
        if (panneau != null)
            panneau.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            joueurDansZone = true;
            AfficherDescription();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            joueurDansZone = false;
            MasquerDescription();
        }
    }


}