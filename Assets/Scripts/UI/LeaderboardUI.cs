using TMPro;
using UnityEngine;

public class LeaderboardUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject visualLeaderboardPanel;
    [SerializeField] private GameObject accessibleLeaderboardPanel;

    [Header("Content")]
    [SerializeField] private Transform visualContent;
    [SerializeField] private Transform accessibleContent;

    [Header("Prefab")]
    [SerializeField] private LeaderboardRowUI rowPrefab;

    [Header("Status")]
    [SerializeField] private TMP_Text visualStatusText;
    [SerializeField] private TMP_Text accessibleStatusText;

    private int requestID;

    public void ShowVisualLeaderboard()
    {
        ShowPanel(visualLeaderboardPanel);

        LoadLeaderboard(GameMode.Visual);
    }

    public void ShowAccessibleLeaderboard()
    {
        ShowPanel(accessibleLeaderboardPanel);

        LoadLeaderboard(GameMode.Accessible);
    }

    public void BackToMainMenu()
    {
        requestID++;

        ShowPanel(mainMenuPanel);
    }

    private void ShowPanel(GameObject selectedPanel)
    {
        mainMenuPanel.SetActive(
            selectedPanel == mainMenuPanel);

        visualLeaderboardPanel.SetActive(
            selectedPanel == visualLeaderboardPanel);

        accessibleLeaderboardPanel.SetActive(
            selectedPanel == accessibleLeaderboardPanel);
    }

    private async void LoadLeaderboard(GameMode mode)
    {
        int currentRequest = ++requestID;

        Transform content = mode == GameMode.Visual
            ? visualContent
            : accessibleContent;

        TMP_Text statusText = mode == GameMode.Visual
            ? visualStatusText
            : accessibleStatusText;

        ClearContent(content);

        statusText.text = "Loading...";

        if (LeaderboardManager.Instance == null)
        {
            statusText.text = "Service unavailable.";
            return;
        }

        var scores = await LeaderboardManager.Instance
            .GetScores(mode);

        if (this == null || currentRequest != requestID)
            return;

        if (scores == null)
        {
            statusText.text = "Could not load leaderboard.";
            return;
        }

        if (scores.Results.Count == 0)
        {
            statusText.text = "No scores yet.";
            return;
        }

        foreach (var entry in scores.Results)
        {
            LeaderboardRowUI row =
                Instantiate(rowPrefab, content);

            row.SetData(
                entry.Rank + 1,
                entry.PlayerName,
                (int)entry.Score
            );
        }

        statusText.text = "";
    }

    private void ClearContent(Transform content)
    {
        foreach (Transform child in content)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }
}