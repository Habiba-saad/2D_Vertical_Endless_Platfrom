using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CloudMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 0.2f;
    [SerializeField] private float padding = 0.5f;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update()
    {
        if (mainCamera == null)
            return;

        transform.position += Vector3.right
                              * moveSpeed
                              * Time.deltaTime;

        float halfWidth = mainCamera.orthographicSize
                          * mainCamera.aspect;

        float rightEdge = mainCamera.transform.position.x
                          + halfWidth;

        float leftEdge = mainCamera.transform.position.x
                         - halfWidth;

        if (spriteRenderer.bounds.min.x > rightEdge + padding)
        {
            float offset = leftEdge - padding
                         - spriteRenderer.bounds.max.x;

            transform.position += Vector3.right * offset;
        }
    }
}