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
        if (equipFlash.WasPressedThisFrame() )
        {
            if (leftItem != null)
            {
                // Detruit item dans la main gauche
                foreach (Transform child in leftHandPos)
                {
                    Destroy(child.gameObject);
                    leftItem = null;
                }
                return;
            }
            if (inventory.Length > 0 && leftItem != inventory[0] && leftHandPos != null)
            {
                Instantiate(inventory[0], leftHandPos);
                leftItem = inventory[0];
            }
            
        }
        
        if (equipWeapon.WasPressedThisFrame())
        {
            if (rightItem != null)
            {
                // Detruit item dans la main droite
                foreach (Transform child in rightHandPos)
                {
                    Destroy(child.gameObject);
                    rightItem = null;
                }
                return;
            }
            if (inventory.Length > 0 && rightItem != inventory[1] && rightHandPos != null)
            {
                Instantiate(inventory[1], rightHandPos);
                rightItem = inventory[1];
            }

        }
    }
}
