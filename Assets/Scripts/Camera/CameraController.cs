using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;

    [SerializeField] private float followOffset = 1f;
    [SerializeField] private float smoothSpeed = 5f;

    private float highestTargetY;

    private void Start()
    {
        highestTargetY = transform.position.y;
    }

    private void LateUpdate()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        float targetY = player.position.y + followOffset;

        highestTargetY = Mathf.Max(
            highestTargetY,
            targetY
        );

        Vector3 targetPosition = new Vector3(
            transform.position.x,
            highestTargetY,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            1f - Mathf.Exp(-smoothSpeed * Time.deltaTime)
        );
    }
}