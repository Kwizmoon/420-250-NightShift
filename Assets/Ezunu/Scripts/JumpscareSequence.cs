using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class JumpscareSequence : MonoBehaviour
{
    [SerializeField] private GameObject player;             // CameraHolder
    [SerializeField] private MonoBehaviour playerMovement;  // PlayerController
    [SerializeField] private GameObject jumpCam;
    [SerializeField] private GameObject flashImg;
    [SerializeField] private AudioSource scream;
    [SerializeField] private float duration = 2.03f;

    public UnityEvent onFinished;   // brancher GameManager.GameOver

    private bool isPlaying = false;

    void Start()
    {
        jumpCam.SetActive(false);
        if (flashImg != null) flashImg.SetActive(false);
    }

    public void Play()
    {
        if (isPlaying) return;
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        isPlaying = true;

        jumpCam.SetActive(true);              // d'abord la caméra du jumpscare
        player.SetActive(false);
        if (playerMovement != null) playerMovement.enabled = false;
        if (flashImg != null) flashImg.SetActive(true);
        if (scream != null) scream.Play();

        yield return new WaitForSeconds(duration);

        if (flashImg != null) flashImg.SetActive(false);
        onFinished?.Invoke();                 // GameOver : la caméra reste sur le monstre
    }
}