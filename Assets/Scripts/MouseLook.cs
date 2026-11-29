using System;
using UnityEngine;

public class MouseLook : MonoBehaviour
{

    [SerializeField] private float mouseSensitivity = 50.0f;
    [SerializeField] private Transform playerBody;
    float xRotation = 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // hide cursor
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        float mouseX = Input.GetAxis("Mouse X")  * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y")  * mouseSensitivity * Time.deltaTime;

        // Forcer à 0 pour éviter la caméra qui tourne toute seule
        if (MathF.Abs(mouseX) < 0.001f) mouseX = 0f;
        if (MathF.Abs(mouseY) < 0.001f) mouseY = 0f;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // limit the rotation


        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
        
        
    }
}
