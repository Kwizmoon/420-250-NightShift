using UnityEngine;

public class DoorPromptTrigger : MonoBehaviour
{
    [SerializeField] private GameObject promptObject;        // « E : ouvrir/fermer »
    [SerializeField] private GameObject lockedPromptObject;  // « Porte verrouillée »
    [SerializeField] private DoorController door;
    [SerializeField] private string playerTag = "Player";

    private bool playerInRange;
    private bool dismissed; // le joueur a utilisé la porte : on cache le prompt jusqu'à ce qu'il parte
    private PlayerInventory playerInventory;

    void Start()
    {
        if (door == null)
            door = GetComponentInParent<DoorController>();

        HideAll(); // Cacher les 2 messages au démarrage
    }

    void Update()
    {
        if (!playerInRange) return;

        bool blocked = IsBlocked();

        if (Input.GetKeyDown(KeyCode.E) && !blocked)
            dismissed = true;

        if (dismissed)
        {
            HideAll();
            return;
        }

        SetActive(lockedPromptObject, blocked);
        SetActive(promptObject, !blocked);
    }

    // Verrouillée et le joueur n'a pas la clé
    private bool IsBlocked()
    {
        if (door == null || !door.IsLocked) return false;
        return playerInventory == null || !playerInventory.Inventory.Has(door.RequiredKeyId);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInRange = true;
        dismissed = false;
        playerInventory = other.GetComponentInParent<PlayerInventory>();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInRange = false;
        playerInventory = null;
        HideAll();
    }

    private void HideAll()
    {
        SetActive(promptObject, false);
        SetActive(lockedPromptObject, false);
    }

    private static void SetActive(GameObject go, bool value)
    {
        // Si le GameObject existe et que son état est différent
        if (go != null && go.activeSelf != value)
            go.SetActive(value);
    }
}