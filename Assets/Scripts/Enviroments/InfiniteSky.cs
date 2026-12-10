using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class InfiniteSky : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float padding = 2f;

    private SpriteRenderer skyRenderer;

    private void Awake()
    {
        skyRenderer = GetComponent<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        float height = mainCamera.orthographicSize * 2f;
        float width = height * mainCamera.aspect;

        skyRenderer.size = new Vector2(
            width + padding,
            height + padding
        );

        Vector3 position = transform.position;

        position.x = mainCamera.transform.position.x;
        position.y = mainCamera.transform.position.y;

        transform.position = position;
    }
}