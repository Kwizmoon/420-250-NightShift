using UnityEngine;

public class DoorController : MonoBehaviour
{

    private Animator animator;
    private bool isOpen = false;
    private bool playerInRange = false;

    public AudioSource doorAudio;

    public AudioClip doorOpen;
    public AudioClip doorClosed;

    public ParticleSystem dustEffect;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        doorAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        AnimatorStateInfo etat = animator.GetCurrentAnimatorStateInfo(0);
        
        bool estClose = etat.IsName("Closed");
        bool estOpen = etat.IsName("DoorHandleOpen");
        bool handleClosed = etat.IsName("DoorHandleClosed");

        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            isOpen = !isOpen;
            animator.SetBool("IsOpen", isOpen); // set l'animation à true
            
            if(dustEffect != null)
            {
                dustEffect.Play();
            }
            
            if (estOpen)
            {

                doorAudio.clip = doorClosed;
                doorAudio.PlayDelayed(0.9f);
            }
            else 
            {         
                doorAudio.PlayOneShot(doorOpen, 3.0f);
            }

            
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
