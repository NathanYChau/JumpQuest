using UnityEngine;

/// <summary>
/// Handles all player movement, jumping, and physics for Jump Quest.
/// Supports both WASD and Arrow Key input.
/// Air control is intentionally forgiving so the game doesn't feel rage-inducing.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Horizontal speed while grounded")]
    public float moveSpeed = 7f;

    [Tooltip("Multiplier applied to horizontal input while airborne (1 = full control)")]
    [Range(0f, 1f)]
    public float airControlMultiplier = 0.85f;

    [Header("Jump Settings")]
    [Tooltip("Initial upward velocity applied on jump")]
    public float jumpForce = 14f;

    [Tooltip("How many extra jumps allowed after leaving the ground (0 = no double jump)")]
    public int extraJumps = 1;

    [Tooltip("Small window after walking off a ledge where the player can still jump")]
    public float coyoteTime = 0.12f;

    [Tooltip("Window before landing where a jump input is remembered and fires on touch")]
    public float jumpBufferTime = 0.15f;

    [Header("Fall Tuning")]
    [Tooltip("Extra gravity multiplier when falling (makes arc feel snappy, not floaty)")]
    public float fallMultiplier = 2.5f;

    [Tooltip("Extra gravity when jump button is released early (variable jump height)")]
    public float lowJumpMultiplier = 2f;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Audio Clips")]
    public AudioClip jumpSound;
    public AudioClip landSound;

    // ── Internal state ────────────────────────────────────────────────────
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private AudioSource audioSource;

    private bool isGrounded;
    private bool wasGrounded;
    private int jumpsRemaining;
    private float coyoteTimer;
    private float jumpBufferTimer;

    // ── Unity Lifecycle ───────────────────────────────────────────────────

    void Awake()
    {
        rb          = GetComponent<Rigidbody2D>();
        sr          = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        CheckGrounded();
        HandleCoyoteTime();
        HandleJumpBuffer();
        HandleFlip();
    }

    void FixedUpdate()
    {
        ApplyHorizontalMovement();
        ApplyBetterGravity();
    }

    // ── Ground Check ──────────────────────────────────────────────────────

    void CheckGrounded()
    {
        wasGrounded = isGrounded;
        isGrounded  = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded)
        {
            jumpsRemaining = extraJumps;

            // Play land sound on the first frame of touching the ground
            if (!wasGrounded && landSound != null)
                audioSource.PlayOneShot(landSound, 0.5f);
        }
    }

    // ── Coyote Time ───────────────────────────────────────────────────────

    /// <summary>
    /// Lets the player jump briefly after walking off a ledge.
    /// Prevents the frustrating "I was one pixel off the edge" feeling.
    /// </summary>
    void HandleCoyoteTime()
    {
        if (isGrounded)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;
    }

    // ── Jump Buffer ───────────────────────────────────────────────────────

    /// <summary>
    /// Stores a jump input briefly so pressing jump just before landing still works.
    /// Makes the controls feel responsive and forgiving.
    /// </summary>
    void HandleJumpBuffer()
    {
        if (jumpBufferTimer > 0f)
            jumpBufferTimer -= Time.deltaTime;

        if (Input.GetButtonDown("Jump"))
            jumpBufferTimer = jumpBufferTime;

        if (jumpBufferTimer > 0f && CanJump())
        {
            PerformJump();
            jumpBufferTimer = 0f;
        }
    }

    // ── Jump Logic ────────────────────────────────────────────────────────

    bool CanJump()
    {
        if (coyoteTimer > 0f)    return true; // grounded or just left a ledge
        if (jumpsRemaining > 0)  return true; // double jump available
        return false;
    }

    void PerformJump()
    {
        // Reset vertical velocity so double-jumps feel consistent
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        if (!isGrounded) jumpsRemaining--;
        coyoteTimer = 0f;

        if (jumpSound != null)
            audioSource.PlayOneShot(jumpSound);
    }

    // ── Horizontal Movement ───────────────────────────────────────────────

    void ApplyHorizontalMovement()
    {
        float input      = Input.GetAxisRaw("Horizontal");
        float multiplier = isGrounded ? 1f : airControlMultiplier;
        float targetX    = input * moveSpeed * multiplier;

        // Lerp gives a slightly smoother feel without being sluggish
        float smoothedX  = Mathf.Lerp(rb.linearVelocity.x, targetX, isGrounded ? 1f : 0.7f);
        rb.linearVelocity = new Vector2(smoothedX, rb.linearVelocity.y);
    }

    // ── Better Gravity ────────────────────────────────────────────────────

    /// <summary>
    /// Extra downward force when falling makes the arc feel snappy.
    /// Releasing jump early cuts the peak for variable jump height.
    /// </summary>
    void ApplyBetterGravity()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    // ── Sprite Flip ───────────────────────────────────────────────────────

    void HandleFlip()
    {
        float input = Input.GetAxisRaw("Horizontal");
        if      (input >  0.01f) sr.flipX = false;
        else if (input < -0.01f) sr.flipX = true;
    }

    // ── Debug Gizmos ──────────────────────────────────────────────────────

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
