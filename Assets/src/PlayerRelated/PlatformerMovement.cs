using UnityEngine;
using UnityEngine.InputSystem;

public class PlatformerMovement : MonoBehaviour
{
    [Header("Rolling Movement")]
    public float maxSpeed = 8f;
    public float acceleration = 45f;
    public float brakeDeceleration = 65f;
    public float rollTorque = 35f;
    public float jumpForce = 10f;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        moveInput = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveInput -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveInput += 1f;

        if (groundCheck != null)
        {
            groundCheck.position = transform.position + Vector3.down * 0.48f;
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        }

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        float targetSpeed = moveInput * maxSpeed;

        bool isTurningAround = (moveInput != 0f && Mathf.Sign(moveInput) != Mathf.Sign(rb.linearVelocity.x));
        float rate = (moveInput == 0f || isTurningAround) ? brakeDeceleration : acceleration;

        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);

        if (moveInput != 0f)
        {
            rb.AddTorque(-moveInput * rollTorque);
        }
    }
}
