using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerJump jump;
    [SerializeField] private GroundDetector groundDetector;

    [Header("Settings")]
    [SerializeField] private PlayerSettings settings;
    [SerializeField] private PlayerBounds playerBounds;
    private void Awake()
    {
        rb.gravityScale = settings.gravityScale;
    }

    private void FixedUpdate()
    {
        groundDetector.CheckGround();

        movement.Move(inputHandler.MovementInput);

        if (inputHandler.ConsumeJumpInput())
        {
            jump.RequestJump();
        }

        jump.Tick();

        playerBounds.ClampPosition();
    }
}