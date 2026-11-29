using System;
using UnityEngine;
using UnityEngine.UI;

public class DoorController : MonoBehaviour
{

    private Animator animator;
    // private bool isOpen = false;
    private bool playerInRange = false;
    private PlayerInventory playerInventory;

    private DoorState state = new DoorState();
    public AudioSource doorAudio;

    public AudioClip doorOpen;
    public AudioClip doorClosed;

    public AudioClip doorLocked;

    public ParticleSystem dustEffect;

    [Header("Verrouillage")]
    [SerializeField] private bool startLocked = false;
    [SerializeField] private string requiredKey = "Key";

    [Header("Interface")]
    [SerializeField] private GameObject lockedPrompt;
    [SerializeField] private float lockedPromptDuration;

    private Coroutine hidePromptRoutine;

    public bool IsOpen => state.IsOpen;
    public bool IsLocked => state.IsLocked;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        animator = GetComponent<Animator>();
        if(doorAudio == null)
            doorAudio = GetComponent<AudioSource>();

        if (startLocked)
        {
            state.Lock();
        }

        // Cacher le prompt pour le verrouillage
        if (lockedPrompt != null)
        {
            lockedPrompt.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TryOpen();
        }
        
    }

    public void TryOpen()
    {
        if (state.IsLocked)
        {
            bool hasKey = playerInventory != null && playerInventory.Inventory.Has(requiredKey);
            if (!hasKey)
            {
                if (doorLocked != null)
                    doorAudio.PlayOneShot(doorLocked);

                ShowLockedPrompt();
                return;
            }
            state.Unlock();
            HideLockedPrompt();
        }
        Toggle();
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

    private void ShowLockedPrompt()
    {
        if (lockedPrompt == null) return; // Si gameobject est null

        lockedPrompt.SetActive(true);

        if (hidePromptRoutine != null)
            StopCoroutine(hidePromptRoutine);
        hidePromptRoutine = StartCoroutine(HidePromptAfterDelay());
    }

    private System.Collections.IEnumerator HidePromptAfterDelay()
    {
        yield return new WaitForSeconds(lockedPromptDuration);
        HideLockedPrompt();
    }

    private void HideLockedPrompt()
    {
        if (hidePromptRoutine != null) // Si coroutine is pas null
        {
            StopCoroutine(hidePromptRoutine); // Arrête le
            hidePromptRoutine = null;
        }
        if (lockedPrompt != null)
            lockedPrompt.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            playerInventory = other.GetComponentInParent<PlayerInventory>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            playerInventory = null;
            HideLockedPrompt();
        }
    }
}
