using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    
    public InputAction moveAction;
    public Vector2 moveInput;
    public InputAction running;
    [SerializeField] private float speed = 4.0f;

    private AudioSource playerAudio;
    public AudioClip audioFootsteps;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction.Enable();
        running.Enable();
        playerAudio = GameObject.Find("Main Camera")
            .GetComponent<AudioSource>();
             
      
    }

    // Update is called once per frame
    void Update()
    {
        if (running.IsPressed())
        {
            speed = 8.0f;
        }
        else
        {
            speed = 4.0f;
        }

        moveInput = moveAction.ReadValue<Vector2>();
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        transform.Translate(moveDirection * Time.deltaTime * speed);

        if (moveInput != Vector2.zero) // Si aucun mouvement
        {
            if (!playerAudio.isPlaying) // Si l'audio ne joue pas
            {
                playerAudio.Play(); // Fais le jouer
            }
        }
        else
        {
            if (playerAudio.isPlaying) // Si le audio joue
            {
                playerAudio.Stop(); // Arrête le
            }
        }
    }
}
