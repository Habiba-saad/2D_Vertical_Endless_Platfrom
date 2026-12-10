using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Services.Authentication;

public class PlayerNameUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject playerNamePanel;

    [Header("UI")]
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button continueButton;
    [SerializeField] private PlayerSetupUI playerSetupUI;

    private AuthenticationManager authManager;

    private string NameKey =>
        "PlayerName_" + AuthenticationService.Instance.PlayerId;

    //private void Start()
    //{
    //    mainMenuPanel.SetActive(false);
    //    playerNamePanel.SetActive(false);

    //    authManager = AuthenticationManager.Instance;

    //    authManager.Authenticated += CheckPlayerName;

    //    if (authManager.IsAuthenticated)
    //    {
    //        CheckPlayerName();
    //    }
    //}
    private void Start()
    {
        authManager = AuthenticationManager.Instance;

        mainMenuPanel.SetActive(true);
        playerNamePanel.SetActive(false);
    }

    public void StartPlayerSetup()
    {
        if (!authManager.IsAuthenticated)
        {
            Debug.LogWarning("Authentication is not ready.");
            return;
        }

        if (PlayerPrefs.HasKey(NameKey))
        {
            playerSetupUI.ShowModeSelection();
        }
        else
        {
            playerSetupUI.ShowPlayerName();
        }
    }

    private void OnDestroy()
    {
        if (authManager != null)
        {
            authManager.Authenticated -= CheckPlayerName;
        }
    }

    private void CheckPlayerName()
    {
        if (PlayerPrefs.HasKey(NameKey))
        {
            ShowMainMenu();
        }
        else
        {
            playerNamePanel.SetActive(true);
        }
    }

    public async void SavePlayerName()
    {
        string playerName = nameInput.text.Trim();

        if (string.IsNullOrWhiteSpace(playerName) ||
            playerName.Length > 50 ||
            playerName.Any(char.IsWhiteSpace))
        {
            statusText.text = "Enter a valid name without spaces.";
            return;
        }

        continueButton.interactable = false;
        statusText.text = "Saving...";

        try
        {
            string savedName =
                await AuthenticationService.Instance
                    .UpdatePlayerNameAsync(playerName);

            PlayerPrefs.SetString(NameKey, savedName);
            PlayerPrefs.Save();

            Debug.Log("Player Name: " + savedName);

            ShowMainMenu();
        }
        catch (Exception e)
        {
            statusText.text = "Could not save name. Try again.";
            Debug.LogError(e.Message);
        }
        finally
        {
            continueButton.interactable = true;
        }
    }

    private void ShowMainMenu()
    {
        playerSetupUI.ShowModeSelection();
    }
}