using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private PlayerSettings settings;
    [SerializeField] private GroundDetector groundDetector;

    public void Move(float input)
    {
        float targetSpeed = input * settings.moveSpeed;

        float accelerationRate =
            Mathf.Abs(input) > 0.01f
            ? settings.acceleration
            : settings.deceleration;

        if (!groundDetector.IsGrounded)
        {
            accelerationRate *= settings.airControl;
        }

        float newVelocityX = Mathf.MoveTowards(
            rb.linearVelocity.x,
            targetSpeed,
            accelerationRate * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector2(
            newVelocityX,
            rb.linearVelocity.y
        );
    }

    public void Stop()
    {
        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );
    }
}