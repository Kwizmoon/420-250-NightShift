
using System;

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class DoorController : MonoBehaviour {
    private Animator animator;
    private bool playerInRange = false;
    private PlayerInventory playerInventory;

    private DoorState state = new DoorState();

    private NavMeshObstacle obstacle;

    public AudioSource doorAudio;
    public AudioClip doorOpen;
    public AudioClip doorClosed;


    public AudioClip doorLocked;


    public ParticleSystem dustEffect;

    [Header("Verrouillage")]
    [SerializeField] private bool startLocked = false;
    [SerializeField] private string requiredKeyId = "Key";

  

    public bool IsOpen => state.IsOpen;
    public bool IsLocked => state.IsLocked;

    public string RequiredKeyId => requiredKeyId;
   

    void Start()
    {
        
        animator = GetComponent<Animator>();
        obstacle = GetComponent<NavMeshObstacle>();

        if (doorAudio == null)
            doorAudio = GetComponent<AudioSource>();


        if (startLocked)
        {
            state.Lock();
        }

        

        if (obstacle != null)
            obstacle.enabled = !state.IsOpen;

    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TryOpen();
        }
    }

    public void TryOpen()
    {
        if (state.IsLocked)
        {
            bool hasKey = playerInventory != null && playerInventory.Inventory.Has(requiredKeyId);
            if (!hasKey)
            {
                if (doorLocked != null)
                    doorAudio.PlayOneShot(doorLocked);
                return;
            }
            state.Unlock();
        }
        Toggle();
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

            playerInventory = other.GetComponentInParent<PlayerInventory>();
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;

        // playerInventory = null;

    }
}

    

