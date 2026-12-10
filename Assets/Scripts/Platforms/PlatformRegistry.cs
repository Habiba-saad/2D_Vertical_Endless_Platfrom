using System.Collections.Generic;
using UnityEngine;

public class PlatformRegistry : MonoBehaviour
{
    private readonly List<Platform> activePlatforms =
        new List<Platform>();

    public IReadOnlyList<Platform> ActivePlatforms
        => activePlatforms;

    public void RegisterPlatform(Platform platform)
    {
        if (!activePlatforms.Contains(platform))
        {
            activePlatforms.Add(platform);
        }
    }

    public void UnregisterPlatform(Platform platform)
    {
        activePlatforms.Remove(platform);
    }

    public void Clear()
    {
        activePlatforms.Clear();
    }
}