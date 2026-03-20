using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // ─── Serialized Fields ──────────────────────────────────────────────
    [Header("Movement")]
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float jumpForce = 12f;

    [Header("Ground Check")]
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.15f;
    [SerializeField] LayerMask groundLayer;

    [Header("Jump Feel")]
    [SerializeField] float fallMultiplier = 2.5f;   // faster fall
    [SerializeField] float lowJumpMultiplier = 2f;  // tap = small jump

    // ─── Private Variables ──────────────────────────────────────────────
    Rigidbody2D rb;
    Animator animator;
    PlayerAudio playerAudio;
    
    bool isGrounded;
    bool isAlive = true;
    float horizontalInput;

    // ─── Lifecycle ───────────────────────────────────────────────────────
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerAudio = GetComponent<PlayerAudio>();
    }

    void Update()
    {
        if (!isAlive) return;

        ReadInput();
        CheckGrounded();
        HandleJump();
        FlipSprite();
        UpdateAnimator();
    }

    void FixedUpdate()
    {
        if (!isAlive) return;
        Move();
        ApplyBetterJumpPhysics();
    }

    // ─── Input ───────────────────────────────────────────────────────────
    void ReadInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal"); // -1, 0, or 1
    }

    // ─── Movement ────────────────────────────────────────────────────────
    void Move()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    // ─── Ground Check ────────────────────────────────────────────────────
    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    // ─── Jump ────────────────────────────────────────────────────────────
    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            playerAudio.PlayJump();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    // ─── Better Jump Feel (Apex trick) ───────────────────────────────────
    void ApplyBetterJumpPhysics()
    {
        if (rb.linearVelocity.y < 0)
        {
            // Falling — apply extra gravity
            rb.linearVelocity += (fallMultiplier - 1) * Physics2D.gravity.y * Time.fixedDeltaTime * Vector2.up;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            // Released jump early — cut height
            rb.linearVelocity += (lowJumpMultiplier - 1) * Physics2D.gravity.y * Time.fixedDeltaTime * Vector2.up;
        }
    }

    // ─── Sprite Flip ────────────────────────────────────────────────────
    void FlipSprite()
    {
        if (horizontalInput > 0)
        {
            if (transform.rotation.y != 0)
                Flip(); 
        }
        else if (horizontalInput < 0)
        {
            if (transform.rotation.y != 1)
                Flip();
        }
    }

    void Flip()
    {
        transform.Rotate(Vector3.up, 180); 
    }

    // ─── Animator ────────────────────────────────────────────────────────
    void UpdateAnimator()
    {
        bool isRunning = Mathf.Abs(horizontalInput) > Mathf.Epsilon;
        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isGrounded", isGrounded);
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    // ─── Public API (called by other scripts) ───────────────────────────
    public void OnDeath()
    {
        isAlive = false;
        animator.SetTrigger("die");
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false;
    }
}