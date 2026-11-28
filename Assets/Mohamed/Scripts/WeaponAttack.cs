using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class WeaponAttack : MonoBehaviour
{

    [SerializeField] private GameObject attackHintUI;
    private bool hasAttackedWithHammer = false;

    void Start()
    {
        if (attackHintUI != null)
        {
            attackHintUI.SetActive(false);
        }

    }


    void Update()
    {
        UpdateAttackHint();

        if (Input.GetButtonDown("Fire1")) // Mouse Right Click
        {
            TriggerWeaponAttack();
        }
    }

    void UpdateAttackHint()
    {
        if (attackHintUI == null || hasAttackedWithHammer)
            return;

        Camera playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera == null)
        {
            attackHintUI.SetActive(false);
            return;
        }

        Transform rightHand = playerCamera.transform.Find("RightHand");
        bool isHammerEquipped = rightHand != null
            && rightHand.childCount > 0
            && rightHand.GetChild(0).GetComponent<HammerSwing>() != null;

        if (attackHintUI.activeSelf != isHammerEquipped)
        {
            attackHintUI.SetActive(isHammerEquipped);
        }
    }

    void TriggerWeaponAttack()
    {

        // 1. Trouve camera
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

            // 4. Triggers l'Animator 
            Animator weaponAnimator = equippedWeapon.GetComponent<Animator>();
            if (weaponAnimator != null)
            {
                weaponAnimator.SetTrigger("Attack");

                // VFX Swing
                HammerSwing hammerSwing = equippedWeapon.GetComponent<HammerSwing>();
                if (hammerSwing != null)
                {
                    hammerSwing.PlayWhoosh();

                    hasAttackedWithHammer = true;
                    if (attackHintUI != null)
                    {
                        attackHintUI.SetActive(false);
                    }
                }
            }

        }
    }


}
