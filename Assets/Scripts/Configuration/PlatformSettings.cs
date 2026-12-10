using UnityEngine;

[CreateAssetMenu(
    fileName = "PlatformSettings",
    menuName = "Game/Platform Settings")]
public class PlatformSettings : ScriptableObject
{
    [Header("Platform Dimensions")]
    public float minWidth = 1.2f;
    public float maxWidth = 2f;

    [Header("Platform Spacing")]
    public float minVerticalGap = 0.8f;
    public float maxVerticalGap = 1.5f;
    public float maxHorizontalGap = 1.8f;
    public float minHorizontalGap = 0f;
    [Header("Generation")]
    public float spawnAheadDistance = 3f;
    public float recycleDistance = 3f;

    [Header("Object Pool")]
    public int initialPoolSize = 20;
}