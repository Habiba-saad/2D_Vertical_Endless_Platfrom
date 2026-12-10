using UnityEngine;

public class PlatformGenerator : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlatformPool platformPool;
    [SerializeField] private PlatformRegistry registry;

    [Header("Settings")]
    [SerializeField] private PlatformSettings settings;
    [SerializeField] private Camera gameCamera;

    [Header("Starting Point")]
    [SerializeField] private Transform startingPoint;

    [Header("Wall Boundaries")]
    [SerializeField] private float wallInset = 0.5f;
    [SerializeField] private float wallPadding = 0.1f;

    private Vector2 lastPlatformPosition;
    private int nextPlatformID;

    private void Start()
    {
        platformPool.InitializePool();

        lastPlatformPosition = startingPoint.position;

        GeneratePlatforms();
    }

    private void Update()
    {
        GeneratePlatforms();

        RecycleOldPlatforms();
    }

    private void GeneratePlatforms()
    {
        float cameraTop =
            gameCamera.transform.position.y +
            gameCamera.orthographicSize;

        float generationLimit =
            cameraTop + settings.spawnAheadDistance;

        while (lastPlatformPosition.y < generationLimit)
        {
            GenerateNextPlatform();
        }
    }

    private void GenerateNextPlatform()
    {
        float width = Random.Range(
            settings.minWidth,
            settings.maxWidth
        );

        Vector2 position = CalculateNextPosition(width);

        Platform platform = platformPool.GetPlatform(
            nextPlatformID,
            position,
            width
        );

        registry.RegisterPlatform(platform);

        lastPlatformPosition = position;

        nextPlatformID++;
    }

    private Vector2 CalculateNextPosition(float width)
    {
        float verticalGap = Random.Range(
            settings.minVerticalGap,
            settings.maxVerticalGap
        );

        float horizontalGap = Random.Range(
            -settings.maxHorizontalGap,
            settings.maxHorizontalGap
        );

        float halfCameraWidth =
            gameCamera.orthographicSize *
            gameCamera.aspect;

        float margin = wallInset + wallPadding;

        float minX =
            gameCamera.transform.position.x -
            halfCameraWidth +
            margin + width / 2f;

        float maxX =
            gameCamera.transform.position.x +
            halfCameraWidth -
            margin - width / 2f;

        float newX = minX <= maxX
            ? Mathf.Clamp(
                lastPlatformPosition.x + horizontalGap,
                minX,
                maxX
            )
            : gameCamera.transform.position.x;

        float newY =
            lastPlatformPosition.y + verticalGap;

        return new Vector2(newX, newY);
    }
    private void RecycleOldPlatforms()
    {
        float cameraBottom =
            gameCamera.transform.position.y -
            gameCamera.orthographicSize;

        float recycleLimit =
            cameraBottom - settings.recycleDistance;

        for (int i = registry.ActivePlatforms.Count - 1;
             i >= 0;
             i--)
        {
            Platform platform =
                registry.ActivePlatforms[i];

            if (platform.Bounds.max.y < recycleLimit)
            {
                registry.UnregisterPlatform(platform);

                platformPool.ReturnPlatform(platform);
            }
        }
    }
}