using UnityEngine;

public class FlashLightController : MonoBehaviour
{

    public GameObject flashlightLight;
    private bool isOn = false;

    public AudioSource flashAudio;

    public AudioClip flashClick;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        flashAudio = GetComponent<AudioSource>();

        if(flashlightLight != null)
        {
            flashlightLight.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            isOn = !isOn;
            flashlightLight.SetActive(isOn);
            flashAudio.PlayOneShot(flashClick, 2.0f);
        }
    }
}
