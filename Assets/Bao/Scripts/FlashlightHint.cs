using UnityEngine;

public class FlashlightHint : MonoBehaviour {
    public GameObject lightHintUI;

    private readonly LightHintState hint = new LightHintState();
    private Transform leftHand;

    void Start()
    {
        GameObject hand = GameObject.Find("LeftHand");
        if (hand != null) leftHand = hand.transform;

        if (lightHintUI != null) lightHintUI.SetActive(false);
    }

    void Update()
    {
        if (lightHintUI == null || leftHand == null) return;

        FlashLightController flash = null;
        if (leftHand.childCount > 0)
            flash = leftHand.GetChild(0).GetComponent<FlashLightController>();

        bool equipped = flash != null;

        // First time the light is turned on, the hint is done for good
        if (equipped && flash.IsOn)
            hint.RegisterFlashLightOn();

        bool show = hint.ShouldShow(equipped);
        if (lightHintUI.activeSelf != show)
            lightHintUI.SetActive(show);
    }
}