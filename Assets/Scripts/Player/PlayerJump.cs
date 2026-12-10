using System;
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private PlayerSettings settings;
    [SerializeField] private GroundDetector groundDetector;

    private float coyoteCounter;
    private float bufferCounter;

    private bool jumpConsumed;

    public event Action Jumped;

    public void RequestJump()
    {
        bufferCounter = settings.jumpBufferTime;
    }

    public void Tick()
    {
        UpdateJumpTimers();

        TryJump();
    }

    private void UpdateJumpTimers()
    {
        if (groundDetector.IsGrounded &&
            rb.linearVelocity.y <= 0f)
        {
            coyoteCounter = settings.coyoteTime;
            jumpConsumed = false;
        }
        else
        {
            coyoteCounter -= Time.fixedDeltaTime;
        }
    }

    private void TryJump()
    {
        bool canJump =
            coyoteCounter > 0f &&
            bufferCounter > 0f &&
            !jumpConsumed;

        if (canJump)
        {
            ExecuteJump();
        }

        bufferCounter -= Time.fixedDeltaTime;
    }

    private void ExecuteJump()
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            settings.jumpForce
        );

        coyoteCounter = 0f;
        bufferCounter = 0f;
        jumpConsumed = true;

        Jumped?.Invoke();
    }

    public void ResetJump()
    {
        coyoteCounter = 0f;
        bufferCounter = 0f;
        jumpConsumed = false;
    }
}