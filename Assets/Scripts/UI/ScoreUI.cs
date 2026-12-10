using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private TMP_Text scoreText;

    private void OnEnable()
    {
        scoreManager.ScoreChanged += UpdateScore;

        UpdateScore(scoreManager.Score);
    }

    private void OnDisable()
    {
        scoreManager.ScoreChanged -= UpdateScore;
    }

    private void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }
}