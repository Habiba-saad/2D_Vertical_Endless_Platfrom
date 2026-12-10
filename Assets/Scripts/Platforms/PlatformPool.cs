using System.Collections.Generic;
using UnityEngine;

public class PlatformPool : MonoBehaviour
{
    [SerializeField] private Platform platformPrefab;
    [SerializeField] private PlatformSettings settings;

    private readonly Queue<Platform> availablePlatforms =
        new Queue<Platform>();

    private bool initialized;

    public void InitializePool()
    {
        if (initialized)
            return;

        for (int i = 0; i < settings.initialPoolSize; i++)
        {
            Platform platform = CreatePlatform();

            availablePlatforms.Enqueue(platform);
        }

        initialized = true;
    }

    private Platform CreatePlatform()
    {
        Platform platform = Instantiate(
            platformPrefab,
            transform
        );

        platform.gameObject.SetActive(false);

        return platform;
    }

    public Platform GetPlatform(
        int id,
        Vector2 position,
        float width)
    {
        Platform platform;

        if (availablePlatforms.Count > 0)
        {
            platform = availablePlatforms.Dequeue();
        }
        else
        {
            platform = CreatePlatform();
        }

        platform.Initialize(id, position, width);

        platform.gameObject.SetActive(true);

        return platform;
    }

    public void ReturnPlatform(Platform platform)
    {
        if (!platform.gameObject.activeSelf)
            return;

        platform.ResetPlatform();

        platform.gameObject.SetActive(false);

        availablePlatforms.Enqueue(platform);
    }
}