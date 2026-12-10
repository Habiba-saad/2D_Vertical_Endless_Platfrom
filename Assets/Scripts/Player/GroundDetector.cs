using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.08f;
    [SerializeField] private LayerMask groundLayer;

    public bool IsGrounded { get; private set; }

    public void CheckGround()
    {
        IsGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            checkRadius,
            groundLayer
        ) != null;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            checkRadius
        );
    }
}