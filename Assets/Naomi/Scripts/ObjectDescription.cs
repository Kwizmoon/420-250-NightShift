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

    // Update is called once per frame
    void Update()
    {
        if (joueurDansZone && Keyboard.current.eKey.wasPressedThisFrame)
        {
            AfficherDescription();
        }
    }

    public void AfficherDescription()
    {
        panneau.SetActive(true);
        typewriter.AfficherTexte(nomObjet + "\n" + description);
    }

    public void MasquerDescription()
    {
        panneau.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            joueurDansZone = true;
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