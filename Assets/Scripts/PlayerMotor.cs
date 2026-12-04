using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    //honestly too many comments....i will comment this better in the future maybe

    // the CC that is on the player
    private CharacterController characterController;

    //variables about the player speed etc
    private Vector3 playerVelocity;
    public float speed = 5f;

    //jumping related variables
    private bool isGrounded;
    public float gravity = -9.8f;
    public float jumpHeight=1f;

    public bool prCrouch;
    public bool crouching;
    public float crouchTimer;

    public bool sprinting;
    public Camera cam;
    //assigning value
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    //see if player is grounded from the CC that is on the player
    void Update()
    {
        isGrounded = characterController.isGrounded;

        if (prCrouch)
        {
            crouchTimer += Time.deltaTime;
            float p = crouchTimer / 1;
            p *= p;
            if (crouching)
            {
                characterController.height = Mathf.Lerp(characterController.height, 1, p);
            }
            else
            {
                characterController.height = Mathf.Lerp(characterController.height, 2, p);
            }
            if (p > 1)
            {
                prCrouch = false;
                crouchTimer = 0f;
            }
        }

    }

    public void Crouch()
    {
        crouching = !crouching;
        crouchTimer = 0f;
        prCrouch = true;
    }

    public void Sprint()
    {
        sprinting = !sprinting;
        if (sprinting)
        {
            speed = 8f;
        }
        else
        {
            speed = 5f;
        }
    }

    //gets input value from onFoot.Movement.ReadValue<Vector2>()
    public void ProcessMovement(Vector2 input)
    {
        //zeros out everything 
        Vector3 moveDirection = Vector3.zero;

        
        moveDirection.x = input.x;
        moveDirection.z = input.y;

        //moves player in the x&y values of moveDirection multiplied by speed
        characterController.Move(transform.TransformDirection(moveDirection) * speed*Time.deltaTime);

        
    }

    public void Jump()
    {
        //jump
        if (isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }
    }
}
