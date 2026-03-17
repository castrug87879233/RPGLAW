using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Modern 2D Square Movement Controller for Unity 6
/// Features: 8-directional movement, smooth acceleration/deceleration,
/// dash ability, sprite flipping, WASD + Arrow Keys + Numpad support
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    #region Inspector Settings

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float deceleration = 25f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("Feel")]
    [SerializeField] private bool smoothMovement = true;

    #endregion

    #region Private State

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 currentVelocity;

    // Dash state
    private bool isDashing;
    private float dashTimer;
    private float dashCooldownTimer;
    private Vector2 dashDirection;

    #endregion

    #region Unity Lifecycle

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    void Update()
    {
        ReadInput();
        HandleDashInput();
        UpdateTimers();
    }

    void FixedUpdate()
    {
        if (isDashing)
            ApplyDash();
        else
            ApplyMovement();
    }

    #endregion

    #region Input

    void ReadInput()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float horizontal = 0f;
        float vertical = 0f;

        // ── Horizontal ──────────────────────────────────────────
        // WASD
        if (kb.dKey.isPressed) horizontal += 1f;
        if (kb.aKey.isPressed) horizontal -= 1f;

        // Arrow Keys
        if (kb.rightArrowKey.isPressed) horizontal += 1f;
        if (kb.leftArrowKey.isPressed)  horizontal -= 1f;

        // Numpad (4 = Left, 6 = Right)
        if (kb.numpad6Key.isPressed) horizontal += 1f;
        if (kb.numpad4Key.isPressed) horizontal -= 1f;

        // ── Vertical ────────────────────────────────────────────
        // WASD
        if (kb.wKey.isPressed) vertical += 1f;
        if (kb.sKey.isPressed) vertical -= 1f;

        // Arrow Keys
        if (kb.upArrowKey.isPressed)   vertical += 1f;
        if (kb.downArrowKey.isPressed) vertical -= 1f;

        // Numpad (8 = Up, 2 = Down)
        if (kb.numpad8Key.isPressed) vertical += 1f;
        if (kb.numpad2Key.isPressed) vertical -= 1f;

        // Normalize so diagonal movement isn't faster
        moveInput = new Vector2(horizontal, vertical).normalized;
    }

    void HandleDashInput()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // Space OR Left Shift OR Right Shift OR Numpad 0 to dash
        bool dashPressed = kb.spaceKey.wasPressedThisFrame
                        || kb.leftShiftKey.wasPressedThisFrame
                        || kb.rightShiftKey.wasPressedThisFrame
                        || kb.numpad0Key.wasPressedThisFrame;

        if (dashPressed && !isDashing && dashCooldownTimer <= 0f)
            StartDash();
    }

    #endregion

    #region Movement

    void ApplyMovement()
    {
        if (smoothMovement)
        {
            float accel = moveInput != Vector2.zero ? acceleration : deceleration;
            currentVelocity = Vector2.MoveTowards(
                currentVelocity,
                moveInput * moveSpeed,
                accel * Time.fixedDeltaTime
            );
        }
        else
        {
            currentVelocity = moveInput * moveSpeed;
        }

        rb.linearVelocity = currentVelocity;
        FlipSprite();
    }

    void FlipSprite()
    {
        if (moveInput.x > 0)
            transform.localScale = new Vector3( Mathf.Abs(transform.localScale.x),
                transform.localScale.y, transform.localScale.z);
        else if (moveInput.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x),
                transform.localScale.y, transform.localScale.z);
    }

    #endregion

    #region Dash

    void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;
        dashDirection = moveInput != Vector2.zero
            ? moveInput
            : Vector2.right * Mathf.Sign(transform.localScale.x);
    }

    void ApplyDash()
    {
        rb.linearVelocity = dashDirection * dashSpeed;
    }

    void UpdateTimers()
    {
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f) isDashing = false;
        }

        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;
    }

    #endregion

    #region Public Helpers

    public bool IsDashing() => isDashing;
    public Vector2 GetVelocity() => rb.linearVelocity;

    #endregion
}