using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponAttack : MonoBehaviour
{

    [SerializeField] private InputAction attack;

    
    void Start()
    {
        
    }


    void Update()
    {
        if (Input.GetButtonDown("Fire1")) // Mouse Right Click
        {
            TriggerWeaponAttack();
        }
    }

    void TriggerWeaponAttack()
    {

        // Trouve la Camera 
        Camera playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera == null)
        {
          return;
        }

        // 2. Trouve la main droite dans camera
        Transform rightHand = playerCamera.transform.Find("RightHand");
        if (rightHand == null)
        {
            return;
        }

        // 3. Check si main droite a un child (weapon)
        if (rightHand.childCount > 0)
        {
            Transform equippedWeapon = rightHand.GetChild(0); // peut just avoir un enfant a la fois alors child 0 marche

            // 4. Triggers the Animator on the weapon prefab
            Animator weaponAnimator = equippedWeapon.GetComponent<Animator>();
            if (weaponAnimator != null)
            {
                weaponAnimator.SetTrigger("Attack");
            }

        }
    }
}
