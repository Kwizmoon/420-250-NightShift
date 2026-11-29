using UnityEngine;

public class FlashlightPrompt : MonoBehaviour
{
    [SerializeField] private GameObject promptObject; // Pour mettre le texte
    [SerializeField] private string playerTag = "Player";

    private bool playerInRange;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(promptObject != null)
        {
            promptObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if(promptObject != null)
            {
                promptObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = true;
            if (promptObject != null)
            {
                promptObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = false;
            if (promptObject != null)
            {
                promptObject.SetActive(false);
            }
        }
    }
}
