using UnityEngine;

public class PlayerBounds : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Collider2D playerCollider;

    public void ClampPosition()
    {
        float halfCameraWidth =
            gameCamera.orthographicSize *
            gameCamera.aspect;

        float halfPlayerWidth =
            playerCollider.bounds.extents.x;

        float minX = gameCamera.transform.position.x
            - halfCameraWidth + halfPlayerWidth;

        float maxX = gameCamera.transform.position.x
            + halfCameraWidth - halfPlayerWidth;

        Vector2 position = rb.position;

        float clampedX = Mathf.Clamp(
            position.x,
            minX,
            maxX
        );

        if (position.x != clampedX)
        {
            rb.position = new Vector2(
                clampedX,
                position.y
            );

            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }
    }
}