using UnityEngine;

public class GameplayUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Panels")]
    [SerializeField] private GameObject gameplayHUD;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;

    private void OnEnable()
    {
        gameManager.StateChanged += UpdateUI;

        UpdateUI(gameManager.CurrentState);
    }

    private void OnDisable()
    {
        gameManager.StateChanged -= UpdateUI;
    }

    private void UpdateUI(GameState state)
    {
        gameplayHUD.SetActive(
            state == GameState.Playing
        );

        gameOverPanel.SetActive(
            state == GameState.GameOver
        );

        pausePanel.SetActive(
            state == GameState.Paused
        );
    }
}
