using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private LandingDetector landingDetector;
    [SerializeField] private int pointsPerPlatform = 10;

    public int Score { get; private set; }

    private int highestPlatformID = -1;

    public event Action<int> ScoreChanged;

    private void OnEnable()
    {
        landingDetector.Landed += RegisterLanding;
    }

    private void OnDisable()
    {
        landingDetector.Landed -= RegisterLanding;
    }

    private void RegisterLanding(Platform platform)
    {
        if (platform.PlatformID <= highestPlatformID)
            return;

        highestPlatformID = platform.PlatformID;

        Score += pointsPerPlatform;

        ScoreChanged?.Invoke(Score);
    }

    public void ResetScore()
    {
        Score = 0;
        highestPlatformID = -1;

        ScoreChanged?.Invoke(Score);
    }
}