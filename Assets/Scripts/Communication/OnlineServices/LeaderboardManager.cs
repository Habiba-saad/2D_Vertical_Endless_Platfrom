using System;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance
    { get; private set; }

    private const string VisualLeaderboardID =
        "global_highscore";

    private const string AccessibleLeaderboardID =
        "accessible_highscore";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private string GetLeaderboardID(GameMode mode)
    {
        return mode == GameMode.Visual
            ? VisualLeaderboardID
            : AccessibleLeaderboardID;
    }

    private bool IsReady()
    {
        return UnityServices.State ==
            ServicesInitializationState.Initialized
            && AuthenticationService.Instance.IsSignedIn;
    }

    public async Task<bool> SubmitScore(
        GameMode mode, int score)
    {
        if (!IsReady())
            return false;

        try
        {
            await LeaderboardsService.Instance
                .AddPlayerScoreAsync(
                    GetLeaderboardID(mode),
                    score
                );

            Debug.Log("Score uploaded successfully.");

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError(
                "Score upload failed: " + e.Message);

            return false;
        }
    }

    public async Task<LeaderboardScoresPage> GetScores(
        GameMode mode)
    {
        if (!IsReady())
            return null;

        try
        {
            return await LeaderboardsService.Instance
                .GetScoresAsync(
                    GetLeaderboardID(mode),
                    new GetScoresOptions
                    {
                        Limit = 50
                    }
                );
        }
        catch (Exception e)
        {
            Debug.LogError(
                "Failed to retrieve scores: " + e.Message);

            return null;
        }
    }
}