using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Jump Settings")]
    public int maxJumpCount = 2;
    private int jumpCount;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Wall Check")]
    public Transform wallCheck;
    public float wallCheckRadius = 0.2f;
    public LayerMask wallLayer;

    [Header("Wall Jump Force")]
    public float wallJumpForceX = 6f;
    public float wallJumpForceY = 7f;

    private Rigidbody2D rb;
    private Animator animator;

    private float moveInput;
    private bool isGrounded;
    private bool isTouchingWall;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        FlipCharacter();
        CheckGround();
        CheckWall();
        HandleJump();
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            rb.linearVelocity.y
        );
    }

    // =========================
    // CORE LOGIC
    // =========================

    void HandleJump()
    {
        if (!Input.GetButtonDown("Jump")) return;

        // WALL JUMP
        if (isTouchingWall && !isGrounded)
        {
            float dir = -transform.localScale.x;

            rb.linearVelocity = Vector2.zero;
            rb.AddForce(
                new Vector2(dir * wallJumpForceX, wallJumpForceY),
                ForceMode2D.Impulse
            );

            jumpCount = 1;

            animator.SetTrigger("WallJump");
            return;
        }

        // NORMAL / DOUBLE JUMP
        if (jumpCount < maxJumpCount)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            jumpCount++;

            if (jumpCount == 1)
                animator.SetTrigger("Jump");
            else
                animator.SetTrigger("DoubleJump");
        }
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (isGrounded)
        {
            jumpCount = 0;
        }
    }

    void CheckWall()
    {
        isTouchingWall = Physics2D.OverlapCircle(
            wallCheck.position,
            wallCheckRadius,
            wallLayer
        );
    }

    void FlipCharacter()
    {
        if (moveInput > 0)
            transform.localScale = Vector3.one;
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    void UpdateAnimation()
    {
        animator.SetBool("isRunning", Mathf.Abs(rb.linearVelocity.x) > 0.1f);
        animator.SetBool("isJumping", !isGrounded);
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isWall", isTouchingWall && !isGrounded);
    }

    // =========================
    // DEBUG
    // =========================

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(wallCheck.position, wallCheckRadius);
        }
    }
}
