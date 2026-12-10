using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;


public class PlayerLook : MonoBehaviourPun
{
    public Transform spine;
    public float mouseSensitivity=15f;
    public Camera cam;

    private float xRotation = 0f;
    private Vector2 lookInput;

    private void Start()
    {

        if (!photonView.IsMine)
        {
            return;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;



        
    }



    private void FixedUpdate()
    {

        
        HandleMouseLook();
    }

    private void LateUpdate()
    {

        
        float newRot = Mathf.Clamp(xRotation, -50f, 50f);
        spine.localRotation = Quaternion.Euler(newRot, 0f, 0f);
    }

    public void OnLook(InputValue value)
    {
        if (!photonView.IsMine)
        {
            return;
        }
        lookInput =value.Get<Vector2>();
    }
    void HandleMouseLook()
    {
        if (lookInput.x != 0f || lookInput.y != 0f)
        {
            float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
            float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -80f, 80f);

            
            cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            
            transform.Rotate(Vector3.up * mouseX);

            float newRot = Mathf.Clamp(xRotation, -50f, 50f);
            spine.localRotation = Quaternion.Euler(newRot, 0f, 0f);
        }
        
    }
}
