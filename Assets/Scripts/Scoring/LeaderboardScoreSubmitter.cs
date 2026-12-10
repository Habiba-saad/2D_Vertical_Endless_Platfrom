using UnityEngine;

public class LeaderboardScoreSubmitter : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private PlayerProfile playerProfile;

    private void OnEnable()
    {
        gameManager.StateChanged += CheckGameState;
    }

    private void OnDisable()
    {
        gameManager.StateChanged -= CheckGameState;
    }

    private async void CheckGameState(GameState state)
    {
        if (state != GameState.GameOver)
            return;

        if (LeaderboardManager.Instance == null)
            return;

        int finalScore = scoreManager.Score;

        bool success = await LeaderboardManager.Instance
            .SubmitScore(playerProfile.Mode, finalScore);

        if (success)
        {
            Debug.Log("Leaderboard updated successfully.");
        }
        else
        {
            Debug.LogWarning("Failed to update leaderboard.");
        }
    }
}