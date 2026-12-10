using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Parallax Settings")]
    [SerializeField, Range(0f, 1f)]
    private float parallaxFactor = 0.5f;

    private float startY;
    private float cameraStartY;

    private void Start()
    {
        startY = transform.position.y;
        cameraStartY = cameraTransform.position.y;
    }

    private void LateUpdate()
    {
        float cameraMovement =
            cameraTransform.position.y - cameraStartY;

        Vector3 position = transform.position;

        position.y = startY +
                     cameraMovement * parallaxFactor;

        transform.position = position;
    }
}