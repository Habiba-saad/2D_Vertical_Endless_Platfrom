using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private HighScoreManager highScoreManager;

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    private void OnEnable()
    {
        highScoreManager.HighScoreChanged += UpdateHighScore;

        scoreText.text = "Score: " + scoreManager.Score;

        UpdateHighScore(highScoreManager.HighScore);
    }

    private void OnDisable()
    {
        highScoreManager.HighScoreChanged -= UpdateHighScore;
    }

    private void UpdateHighScore(int highScore)
    {
        highScoreText.text = "High Score: " + highScore;
    }
}