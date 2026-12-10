using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    public float MovementInput { get; private set; }

    private bool jumpRequested;

    private void Update()
    {
        MovementInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump"))
        {
            jumpRequested = true;
        }
    }

    public bool ConsumeJumpInput()
    {
        bool requested = jumpRequested;
        jumpRequested = false;

        return requested;
    }
}