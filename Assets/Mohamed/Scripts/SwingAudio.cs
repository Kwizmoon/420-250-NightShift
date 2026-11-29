using UnityEngine;

public class SwingAudio : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip attackAudio;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // Fonction utiliser par l'Animation Event
    public void PlaySwingSound()
    {
        if (audioSource != null && attackAudio != null)
        {
            audioSource.PlayOneShot(attackAudio, 1f);
        }
    }
}
