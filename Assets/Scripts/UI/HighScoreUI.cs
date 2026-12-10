using TMPro;
using UnityEngine;

public class HighScoreUI : MonoBehaviour
{
    [SerializeField] private HighScoreManager highScoreManager;
    [SerializeField] private TMP_Text highScoreText;

    private void OnEnable()
    {
        highScoreManager.HighScoreChanged += UpdateUI;

        UpdateUI(highScoreManager.HighScore);
    }

    private void OnDisable()
    {
        highScoreManager.HighScoreChanged -= UpdateUI;
    }

    private void UpdateUI(int highScore)
    {
        highScoreText.text = "High Score: " + highScore;
    }
}