using UnityEngine;
using UnityEngine.InputSystem;

public class ItemEquip : MonoBehaviour
{
    [SerializeField] private GameObject[] inventory;

    private Transform leftHandPos;
    private Transform rightHandPos;

    public InputAction equipFlash;
    public InputAction equipWeapon;

    private readonly HandSlot<GameObject> leftSlot = new HandSlot<GameObject>();
    private readonly HandSlot<GameObject> rightSlot = new HandSlot<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        equipFlash.Enable();
        equipWeapon.Enable();

        if (GameObject.Find("LeftHand") != null)
            leftHandPos = GameObject.Find("LeftHand").transform;

        if (GameObject.Find("RightHand") != null)
            rightHandPos = GameObject.Find("RightHand").transform;


    }

    // Update is called once per frame
    void Update()
    {
        if (equipFlash.WasPressedThisFrame()) ToggleItem(leftSlot, leftHandPos, 0);
        if (equipWeapon.WasPressedThisFrame()) ToggleItem(rightSlot, rightHandPos, 1);
    }

    private void ToggleItem(HandSlot<GameObject> slot, Transform hand, int index)
    {
        if (hand == null) return;

        GameObject item = index < inventory.Length ? inventory[index] : null;

        switch (slot.Toggle(item))
        {
            case EquipResult.Equipped:
                Instantiate(slot.Current, hand);
                break;
            case EquipResult.Unequipped:
                foreach (Transform child in hand) Destroy(child.gameObject);
                break;
        }
    }
}
