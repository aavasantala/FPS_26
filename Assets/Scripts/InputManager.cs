using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.VisualScripting.Member;
using Unity.Netcode;
using System.ComponentModel;
using System;

public class InputManager : MonoBehaviour
{
    public float defaultMoveSpeed = 1f;
    public float sprintSpeed = 2f;
    public float moveSpeed = 1f;
    public float jumpForce = 5f;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    public Rigidbody rb;
    public Vector2 moveInput;
    public bool isGrounded;
    public bool isSprinting=true;
    public bool crouching;
    public bool isWalking;
    public bool isWalkingBack;
    public bool isStRight;
    public bool isStLeft;
    public bool isJump;
    public bool isSprintingBack;


    public AudioClip plop1;
    public AudioClip plop2;
    public AudioClip plop3;
    public float timer = 0;
    public AudioClip[] plops;

    public Animator animator;


    //inputactions from the action map
    public PlayerInput playerInput;
    public PlayerInput.OnFootActions onFoot;
    public AudioSource source;

    //initialize

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        //playerInput = GetComponent<PlayerInput>();
    }

    private void Update()
    {
        
        CheckGround();

        timer += Time.deltaTime;

        //if not moving && isSprinting => no longer sprinting
        if (rb.linearVelocity.x == 0 && rb.linearVelocity.z == 0 && isSprinting)
        {
            isSprinting = false;
            moveSpeed = defaultMoveSpeed;
        }
        if(moveInput.x==0 && moveInput.y==0)
        {
            isWalking = false;
        }
        if(rb.linearVelocity.x != 0 && rb.linearVelocity.z != 0)
        {
            if (moveInput.y==1)
            {
                isWalking = true;

            }
            if (moveInput.y==-1)
            {
                isWalkingBack = true;
                if (isSprinting)
                {
                    isSprintingBack = true;
                }
            }
            else if (moveInput.x==1)
            {
                isStRight = true;
                
            }
            else if (moveInput.x==-1)
            {
                isStLeft = true;
                
            }
            else
            {
                isSprintingBack = false;
                isWalkingBack = false;
                isStLeft = false;
                isStRight = false;
            }
        }
        else
        {
            isSprintingBack = false;
            isWalkingBack = false;
            isStLeft = false;
            isStRight = false;
            isWalking = false;
        }
        if (rb.linearVelocity.y > 0.5f)
        {
            isJump = true;
        }
        else
        {
            isJump = false;
        }
    }
    private void LateUpdate()
    {
        
        //this is gonna be so unoptimised.....
        if (isWalking)
        {
            animator.SetBool("isWalking", true);
        }
        if (!isWalking)
        {
            animator.SetBool("isWalking", false);
        }

        if (isWalkingBack)
        {
            animator.SetBool("isWalkingBack", true);
        }
        if (!isWalkingBack)
        {
            animator.SetBool("isWalkingBack", false);
        }

        if (isSprinting)
        {
            animator.SetBool("isRunning", true);
        }
        if (!isSprinting)
        {
            animator.SetBool("isRunning", false);
        }

        if (isSprinting && moveInput.y==-1)
        {
            animator.SetBool("isRunningBack", true);
        }
        if (moveInput.y != -1)
        {
            animator.SetBool("isRunningBack", false);
        }

        if (isJump)
        {
            animator.SetBool("isJumping", true);
        }
        if (!isJump)
        {
            animator.SetBool("isJumping", false);
        }

        if (moveInput.x==-1)
        {
            animator.SetBool("strafeLeft", true);
        }
        if (moveInput.x!=-1)
        {
            animator.SetBool("strafeLeft", false);
        }

        if (moveInput.x == 1)
        {
            animator.SetBool("strafeRight", true);
        }
        if (moveInput.x != 1)
        {
            animator.SetBool("strafeRight", false);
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
                moveSpeed = sprintSpeed;
            }
            else if (!crouching)
            {
                moveSpeed = defaultMoveSpeed;
            }
        }
        
    }

    //change size when crouching
    void OnCrouch()
    {
        //crouching = !crouching;

        //if (crouching)
        //{
        //    transform.localScale = new Vector3(transform.localScale.x, 0.5f, transform.localScale.z);
        //    moveSpeed = defaultMoveSpeed-0.5f;
        //    if (isSprinting)
        //    {
        //        isSprinting = false;
        //    }
        //}
        //else
        //{
        //    transform.localScale = new Vector3(transform.localScale.x, 1f, transform.localScale.z);
        //    moveSpeed = defaultMoveSpeed;
        //}
    }

    //get moveinput from the playerinput and do some stuff with it, honestly i'm not sure what
    //and then add velocity to the player based on the input values
    void MovePlayer()
    {
        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        direction.Normalize();
        rb.linearVelocity = new Vector3(direction.x * moveSpeed, rb.linearVelocity.y, direction.z * moveSpeed);


        if ((moveInput.x!=0||moveInput.y!=0)&&isSprinting)
        {

            int rand = UnityEngine.Random.Range(0, 2);

            switch (rand)
            {
                case 0:

                    if (timer < 0.3f)
                    {

                        break;
                    }
                    source.clip = plop1;
                    source.Play();
                    timer = 0;
                    break;

                case 1:
                    if (timer < 0.3f)
                    {

                        break;
                    }
                    source.clip = plop2;
                    source.Play();
                    timer = 0;
                    break;
                case 2:

                    if (timer < 0.3f)
                    {

                        break;
                    }
                    source.clip = plop3;
                    source.Play();
                    timer = 0;
                    break;
                
            }
        }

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
