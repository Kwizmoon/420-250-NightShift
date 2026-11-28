using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private string itemId = "Flashlight";
    [SerializeField] private string playerTag = "Player";

    [SerializeField] private MonoBehaviour equipToEnable;

    private PlayerInventory playerInRange;
    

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
                gameObject.SetActive(false); // L'objet disparaît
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
