using UnityEngine;
using UnityEngine.UI;

public class DoorController : MonoBehaviour
{

    private Animator animator;
    // private bool isOpen = false;
    private bool playerInRange = false;

    private DoorState state = new DoorState();
    public AudioSource doorAudio;

    public AudioClip doorOpen;
    public AudioClip doorClosed;

    public ParticleSystem dustEffect;

    public bool IsOpen => state.IsOpen;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        if(doorAudio == null)
            doorAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Toggle();
        }
        
    }

    public void Toggle()
    {
        if (!state.Toggle())
        {
            return;
        }

        animator.SetBool("IsOpen", state.IsOpen);

        if(dustEffect != null)
        {
            dustEffect.Play();
        }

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
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
