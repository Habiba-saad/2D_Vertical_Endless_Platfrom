using System;
using UnityEngine;

public class HighScoreManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerProfile playerProfile;

    private string highScoreKey;

    public int HighScore { get; private set; }

    public event Action<int> HighScoreChanged;

    private void OnEnable()
    {
        gameManager.StateChanged += CheckGameState;
    }

    private void OnDisable()
    {
        gameManager.StateChanged -= CheckGameState;
    }

    private void Start()
    {
        highScoreKey =
            "HighScore_" +
            playerProfile.playerID + "_" +
            playerProfile.Mode;

        HighScore = PlayerPrefs.GetInt(highScoreKey, 0);

        HighScoreChanged?.Invoke(HighScore);
    }

    private void CheckGameState(GameState state)
    {
        if (state == GameState.GameOver)
        {
            SaveHighScore();
        }
    }

    private void SaveHighScore()
    {
        if (scoreManager.Score <= HighScore)
            return;

        HighScore = scoreManager.Score;

        PlayerPrefs.SetInt(highScoreKey, HighScore);
        PlayerPrefs.Save();

        HighScoreChanged?.Invoke(HighScore);
    }
}