using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private string itemId = "Flashlight";
    [SerializeField] private string playerTag = "Player";
    private GameObject hammer;

    [SerializeField] private MonoBehaviour equipToEnable;

    [Header("Interface (optionnel)")]
    [SerializeField] private GameObject promptToHide; // Text du canvas
    private PlayerInventory playerInRange;


    private void Start()
    {
        hammer = GameObject.Find("Hammer");
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInRange != null && Input.GetKeyDown(KeyCode.E))
        {
            if (playerInRange.Inventory.Add(itemId))
            {
                if(equipToEnable != null)
                {
                    equipToEnable.enabled = true; // ItemEquip se met à fonctionner
                }

                if(promptToHide != null)
                {
                    promptToHide.SetActive(false); // Prompt disparaît
                }

                gameObject.SetActive(false); // L'objet disparaît
                hammer.SetActive(false);
                Debug.Log("Ramassé : " + itemId);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = other.GetComponentInParent<PlayerInventory>();
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = null;
        }
    }
}
