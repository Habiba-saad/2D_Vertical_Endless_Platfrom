using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class InfiniteCloudLayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera gameCamera;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 0.25f;

    private Transform[,] cloudTiles;

    private float tileWidth;
    private float tileHeight;

    private Vector3 startPosition;

    private float horizontalOffset;

    private int columns;
    private int rows;

    private void Start()
    {
        SpriteRenderer original = GetComponent<SpriteRenderer>();

        tileWidth = original.bounds.size.x;
        tileHeight = original.bounds.size.y;

        startPosition = transform.position;

        float cameraHeight =
            gameCamera.orthographicSize * 2f;

        float cameraWidth =
            cameraHeight * gameCamera.aspect;

        columns = Mathf.CeilToInt(
            cameraWidth / tileWidth
        ) + 2;

        rows = Mathf.CeilToInt(
            cameraHeight / tileHeight
        ) + 2;

        cloudTiles = new Transform[columns, rows];

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                GameObject cloud = new GameObject(
                    $"Cloud_{x}_{y}"
                );

                cloud.transform.SetParent(
                    transform.parent
                );

                cloud.transform.localScale =
                    transform.localScale;

                SpriteRenderer renderer =
                    cloud.AddComponent<SpriteRenderer>();

                renderer.sprite = original.sprite;
                renderer.sharedMaterial =
                    original.sharedMaterial;

                renderer.sortingLayerID =
                    original.sortingLayerID;

                renderer.sortingOrder =
                    original.sortingOrder;

                renderer.color = original.color;

                cloudTiles[x, y] = cloud.transform;
            }
        }

        original.enabled = false;

        UpdateCloudPositions();
    }

    private void LateUpdate()
    {
        horizontalOffset = Mathf.Repeat(
            horizontalOffset + moveSpeed * Time.deltaTime,
            tileWidth
        );

        UpdateCloudPositions();
    }

    private void UpdateCloudPositions()
    {
        Vector3 cameraPosition =
            gameCamera.transform.position;

        float cameraLeft =
            cameraPosition.x -
            gameCamera.orthographicSize *
            gameCamera.aspect;

        float cameraBottom =
            cameraPosition.y -
            gameCamera.orthographicSize;

        float baseX = startPosition.x - horizontalOffset;

        float firstX = baseX + Mathf.Floor(
            (cameraLeft - baseX) / tileWidth
        ) * tileWidth;

        float firstY = startPosition.y + Mathf.Floor(
            (cameraBottom - startPosition.y) / tileHeight
        ) * tileHeight;

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                cloudTiles[x, y].position =
                    new Vector3(
                        firstX + x * tileWidth,
                        firstY + y * tileHeight,
                        startPosition.z
                    );
            }
        }
    }
}