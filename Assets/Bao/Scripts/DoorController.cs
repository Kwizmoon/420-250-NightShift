
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class DoorController : MonoBehaviour {
    private Animator animator;
    private bool playerInRange = false;

    private DoorState state = new DoorState();

    private NavMeshObstacle obstacle;

    public AudioSource doorAudio;
    public AudioClip doorOpen;
    public AudioClip doorClosed;
    public ParticleSystem dustEffect;

    public bool IsOpen => state.IsOpen;

    void Start()
    {
        animator = GetComponent<Animator>();
        obstacle = GetComponent<NavMeshObstacle>();

        if (doorAudio == null)
            doorAudio = GetComponent<AudioSource>();

        if (obstacle != null)
            obstacle.enabled = !state.IsOpen;
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Toggle();
        }
    }

    public void Toggle()
    {
        if (!state.Toggle())
            return;

        animator.SetBool("IsOpen", state.IsOpen);

        if (obstacle != null)
            obstacle.enabled = !state.IsOpen;

        if (dustEffect != null)
            dustEffect.Play();

        if (state.IsOpen)
        {
            doorAudio.PlayOneShot(doorOpen, 3.0f);
        }
        else
        {
            doorAudio.clip = doorClosed;
            doorAudio.PlayDelayed(DoorState.CloseSoundDelay);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }
}
