using UnityEngine;

public class FlashLightController : MonoBehaviour
{
    [SerializeField] private GameObject flashlightLight;
    [SerializeField] private AudioSource flashAudio;
    [SerializeField] private AudioClip flashClick;

    public bool IsOn { get; private set; }

    void Start()
    {
        if (flashAudio == null)
            flashAudio = GetComponent<AudioSource>(); // seulement si rien n'est assigné

        if (flashlightLight == null)
            flashlightLight = GetComponentInChildren<Light>(true)?.gameObject;

        if (flashlightLight != null)
            flashlightLight.SetActive(false);
        else
            Debug.LogWarning("FlashLightController : aucun Spot Light trouvé", this);
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.F)) return;
        if (flashlightLight == null) return;

        IsOn = !IsOn;
        flashlightLight.SetActive(IsOn);

        if (flashAudio != null && flashClick != null)
            flashAudio.PlayOneShot(flashClick, 2.0f);
    }
}