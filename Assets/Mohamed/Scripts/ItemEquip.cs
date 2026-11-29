using UnityEngine;
using UnityEngine.InputSystem;

public class ItemEquip : MonoBehaviour
{
    [SerializeField] private GameObject[] inventory;

    private GameObject rightItem;
    private GameObject leftItem;

    private Transform leftHandPos;
    private Transform rightHandPos;

    public InputAction equipFlash;
    public InputAction equipWeapon;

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
        if (equipFlash.WasPressedThisFrame())
            ToggleItem(ref leftItem, leftHandPos, 0);

        if (equipWeapon.WasPressedThisFrame())
            ToggleItem(ref rightItem, rightHandPos, 1);
    }

    private void ToggleItem(ref GameObject equipped, Transform hand, int index)
    {
        if (hand == null) return;

        if (equipped != null)
        {
            foreach (Transform child in hand)
                Destroy(child.gameObject);
            equipped = null;          // hors de la boucle
            return;
        }

        if (index >= inventory.Length) return;   // protège inventory[1]

        Instantiate(inventory[index], hand);
        equipped = inventory[index];
    }
}
