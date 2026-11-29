using UnityEngine;

public class WeaponAttack : MonoBehaviour {
    [SerializeField] private GameObject attackHintUI;

    private readonly AttackHintState hint = new AttackHintState();
    private Transform rightHand;

    void Start()
    {
        Camera cam = GetComponentInChildren<Camera>();
        if (cam != null) rightHand = cam.transform.Find("RightHand");

        if (attackHintUI != null) attackHintUI.SetActive(false);
    }

    void Update()
    {
        UpdateAttackHint();

        if (Input.GetButtonDown("Fire1")) // Clic gauche
            TriggerWeaponAttack();
    }

    private Transform GetEquippedWeapon() =>
        rightHand != null && rightHand.childCount > 0 ? rightHand.GetChild(0) : null;

    void UpdateAttackHint()
    {
        if (attackHintUI == null) return;

        bool hammerEquipped = GetEquippedWeapon()?.GetComponent<HammerSwing>() != null;
        bool show = hint.ShouldShow(hammerEquipped);

        if (attackHintUI.activeSelf != show)
            attackHintUI.SetActive(show);
    }

    void TriggerWeaponAttack()
    {
        Transform weapon = GetEquippedWeapon();
        if (weapon == null) return;

        Animator animator = weapon.GetComponent<Animator>();
        if (animator == null) return;

        animator.SetTrigger("Attack");

        HammerSwing hammer = weapon.GetComponent<HammerSwing>();
        if (hammer != null)
        {
            hammer.PlayWhoosh();
            hint.RegisterHammerAttack();
        }
    }
}