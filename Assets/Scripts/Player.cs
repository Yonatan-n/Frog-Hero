using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{

    public int health = 100;
    public const int SPIKE_DMG = 20;
    private InputAction moveAction;
    private Vector2 moveInput;
    private bool isJumpStarted = false;
    private bool isJumpHolding = false;
    private bool isGrounded;
    int jumpsCounter;

    InputAction jumpAction;
    [SerializeField] float groundCheckRadius = 0.2f;
    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 7f;
    [SerializeField] int extraJumpsValue = 1;
    // [SerializeField] float SlamForce = 7f;

    Rigidbody2D rb;
    Animator animator;
    SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        jumpsCounter = extraJumpsValue;
        moveAction = new InputAction("Move", binding: "<Gamepad>/leftStick");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        moveAction.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        moveAction.canceled += ctx => moveInput = Vector2.zero; // stop on key release
        moveAction.Enable();

        jumpAction = new InputAction("Jump", InputActionType.Value);
        jumpAction.AddCompositeBinding("1DAxis")
            .With("Positive", "<Keyboard>/space");
        jumpAction.performed += ctx =>
        {
            isJumpStarted = true;
        };
        jumpAction.canceled += ctx =>
        {
            isJumpStarted = false;
            isJumpHolding = false;
        };
        jumpAction.Enable();

    }


    void Update()
    {
        // Debug.Log("Movement input: " + moveInput);
        // move left/right 
        rb.linearVelocity = new Vector2(moveSpeed * moveInput.x, rb.linearVelocityY);

        // first, reset jump counter, to avoid reset after jump is being performed

        if (isGrounded && isJumpStarted)
        {
            // jump from ground    
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce * 1);
            isJumpStarted = false; // reset to prevent continus jump by holding space
        }
        else if (isGrounded)
        {
            // reset on ground
            jumpsCounter = extraJumpsValue;
        }
        else if (isJumpStarted && jumpsCounter-- > 0)
        {
            // air jump
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce * 1);
            isJumpStarted = false; // reset to prevent continus jump by holding space
        }
        else if (isJumpHolding)
        {
            // holding jump
            // rb.linearVelocity = new Vector2(rb.linearVelocityX, SlamForce * -1);
        }


        SetAnimation();
    }

    void OnDestroy()
    {
        // Unsubscribe and disable the action when the object is destroyed
        moveAction.Disable();
        moveAction.Dispose();

        jumpAction.Disable();
        jumpAction.Dispose();

    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void SetAnimation()
    {
        var anim_idle = "Player_Idle";
        var anim_walk = "Player_Walk";
        var anim_jump = "Player_Jump";
        var anim_fall = "Player_Fall";

        spriteRenderer.flipX = moveInput.x < 0; // flip if going backwards
        if (isGrounded)
        {
            if (moveInput == Vector2.zero)
                animator.Play(anim_idle);
            else
                animator.Play(anim_walk);
        }
        else
        {
            // jump
            Debug.Log("here jump" + (rb.linearVelocityY > 0).ToString());
            if (rb.linearVelocityY > 0)
                animator.Play(anim_jump);
            else
                animator.Play(anim_fall);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Damage")
        {
            ChangeHealth(-SPIKE_DMG);
            // half jump
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce / 2);
            StartCoroutine(ReciveDamage());
        }
    }
    IEnumerator ReciveDamage()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white; // reset
    }
    void ChangeHealth(int change)
    {
        health += change;
        if (health <= 0)
        {
            Die();
        }
    }
    void Die()
    {
        SceneLoader.ReloadCurrentScene();
    }
}
