using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    
    public InputAction moveAction;
    public Vector2 moveInput;
    public InputAction running;
    [SerializeField] private float speed = 10.0f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction.Enable();
        running.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (running.IsPressed())
        {
            speed = 30.0f;
        }
        else
        {
            speed = 10.0f;
        }

        moveInput = moveAction.ReadValue<Vector2>();
        
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);

        transform.Translate(moveDirection * Time.deltaTime * speed);
      
    }
}
