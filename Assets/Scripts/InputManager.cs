using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    public Rigidbody rb;
    public Vector2 moveInput;
    public bool isGrounded;
    private bool isSprinting;
    private bool crouching;

    //inputactions from the action map
    public PlayerInput playerInput;
    public PlayerInput.OnFootActions onFoot;

    //initialize
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void Update()
    {
        CheckGround();

        //if not moving && isSprinting => no longer sprinting
        if (rb.linearVelocity.x == 0 && rb.linearVelocity.z == 0 && isSprinting)
        {
            isSprinting = false;
            moveSpeed = 5f;
        }
    }

    //physics related stuff like player movement into fixedupdate
    private void FixedUpdate()
    {
        MovePlayer();
    }

    //these onjump, onmovement etc... are invoked by the playerinput component on the player

    void OnJump()
    {
        if (isGrounded)
        {
            rb.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
        }
        
    }

    void OnMovement(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void OnSprint()
    {
        //if not standing or crouching => start sprinting, otherwise see if not crouching => change to normal speed
        if (rb.linearVelocity.x != 0 || rb.linearVelocity.z != 0)
        {
            isSprinting = !isSprinting;

            if (isSprinting && !crouching)
            {
                moveSpeed = 8f;
            }
            else if (!crouching)
            {
                moveSpeed = 5f;
            }
        }
        
    }

    //change size when crouching
    void OnCrouch()
    {
        crouching = !crouching;

        if (crouching)
        {
            transform.localScale = new Vector3(transform.localScale.x, 0.5f, transform.localScale.z);
            moveSpeed = 3.5f;
            if (isSprinting)
            {
                isSprinting = false;
            }
        }
        else
        {
            transform.localScale = new Vector3(transform.localScale.x, 1f, transform.localScale.z);
            moveSpeed = 5f;
        }
    }

    //get moveinput from the playerinput and do some stuff with it, honestly i'm not sure what
    //and then add velocity to the player based on the input values
    void MovePlayer()
    {
        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        direction.Normalize();
        rb.linearVelocity = new Vector3(direction.x * moveSpeed, rb.linearVelocity.y, direction.z * moveSpeed);
    }
    
    public void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
    }

    //No longer needed, does not work anymore
    /*
    private void OnEnable()
    {
        onFoot.Enable();
    }
    private void OnDisable()
    {
        onFoot.Disable();
    }
    */
}
