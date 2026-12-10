using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GroundDetector groundDetector;

    private void Update()
    {
        float verticalVelocity = rb.linearVelocity.y;

        bool isGrounded = groundDetector.IsGrounded
                          && verticalVelocity <= 0.1f;

        animator.SetBool("IsGrounded", isGrounded);

        animator.SetFloat("VerticalVelocity", verticalVelocity);
    }
}