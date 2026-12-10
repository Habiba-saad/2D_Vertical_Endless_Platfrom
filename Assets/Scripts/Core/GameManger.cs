using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private FallDetector fallDetector;

    public GameState CurrentState { get; private set; }
        = GameState.Playing;

    public event Action<GameState> StateChanged;

    private void OnEnable()
    {
        fallDetector.Fallen += GameOver;
    }

    private void OnDisable()
    {
        fallDetector.Fallen -= GameOver;
    }

    private void Start()
    {
        Time.timeScale = 1f;
    }

    private void ChangeState(GameState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;

        Time.timeScale =
            newState == GameState.Playing ? 1f : 0f;

        StateChanged?.Invoke(CurrentState);
    }

    public void PauseGame()
    {
        if (CurrentState == GameState.Playing)
            ChangeState(GameState.Paused);
    }

    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
            ChangeState(GameState.Playing);
    }

    private void GameOver()
    {
        if (CurrentState == GameState.Playing)
            ChangeState(GameState.GameOver);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}