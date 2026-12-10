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

    [Header("AI - Adaptive Difficulty")]
    [SerializeField] private AdaptiveDifficultyManager dda;

    private Vector2 lastPlatformPosition;
    private int nextPlatformID;

    private void Start()
    {
        platformPool.InitializePool();

        lastPlatformPosition = startingPoint.position;

        if (dda != null)
        {
            dda.Initialize(
                settings.minWidth,
                settings.maxWidth,
                settings.minVerticalGap,
                settings.maxVerticalGap,
                settings.minHorizontalGap,
                settings.maxHorizontalGap
            );
        }

        GeneratePlatforms();
    }

    private void Update()
    {
        GeneratePlatforms();
        RecycleOldPlatforms();
    }

    private float[] ActiveBounds()
    {
        if (dda != null &&
            dda.TryGetBounds(out float[] bounds))
        {
            return bounds;
        }

        return new float[]
        {
            settings.minWidth,
            settings.maxWidth,
            settings.minVerticalGap,
            settings.maxVerticalGap,
            settings.minHorizontalGap,
            settings.maxHorizontalGap
        };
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
        float[] bounds = ActiveBounds();

        float width = Random.Range(
            bounds[0],
            bounds[1]
        );

        Vector2 position = CalculateNextPosition(
            width,
            bounds
        );

        Platform platform = platformPool.GetPlatform(
            nextPlatformID,
            position,
            width
        );

        if (dda != null)
        {
            dda.StampPlatform(platform);
        }

        registry.RegisterPlatform(platform);

        lastPlatformPosition = position;

        nextPlatformID++;
    }

    private Vector2 CalculateNextPosition(
        float width,
        float[] bounds)
    {
        float verticalGap = Random.Range(
            bounds[2],
            bounds[3]
        );

        float halfCameraWidth =
            gameCamera.orthographicSize *
            gameCamera.aspect;

        float minX =
            gameCamera.transform.position.x -
            halfCameraWidth +
            wallInset +
            wallPadding +
            width / 2f;

        float maxX =
            gameCamera.transform.position.x +
            halfCameraWidth -
            wallInset -
            wallPadding -
            width / 2f;

        float newX;

        if (minX > maxX)
        {
            newX = (minX + maxX) / 2f;
        }
        else if (dda != null && dda.TryGetBounds(out _))
        {
            newX = AdaptiveDifficultyManager.ChooseX(
                lastPlatformPosition.x,
                bounds[4],
                bounds[5],
                minX,
                maxX
            );
        }
        else
        {
            float horizontalGap = Random.Range(
                -settings.maxHorizontalGap,
                settings.maxHorizontalGap
            );

            newX = Mathf.Clamp(
                lastPlatformPosition.x + horizontalGap,
                minX,
                maxX
            );
        }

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