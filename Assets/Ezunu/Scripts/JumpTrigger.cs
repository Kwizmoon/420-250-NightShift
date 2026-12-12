using System.Collections;
using UnityEngine;

public class JumpTrigger : MonoBehaviour
{
    public AudioSource scream;
    public GameObject player;      // CameraHolder
    public GameObject jumpCam;
    public GameObject FlashImg;

    [SerializeField] private MonoBehaviour playerMovement; // PlayerController
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float jumpDuration = 2.03f;
    [SerializeField] private bool onlyOnce = true;

    private bool isPlaying = false;
    private bool hasPlayed = false;

    void Start()
    {
        jumpCam.SetActive(false);
        FlashImg.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (isPlaying || (onlyOnce && hasPlayed)) return;

        StartCoroutine(PlayJumpscare());
    }

    private IEnumerator PlayJumpscare()
    {
        isPlaying = true;
        hasPlayed = true;

        if (playerMovement != null) playerMovement.enabled = false;

        player.SetActive(false);
        jumpCam.SetActive(true);
        FlashImg.SetActive(true);
        scream.Play();

        yield return new WaitForSeconds(jumpDuration);

        jumpCam.SetActive(false);
        FlashImg.SetActive(false);
        player.SetActive(true);

        if (playerMovement != null) playerMovement.enabled = true;
        isPlaying = false;
    }
}