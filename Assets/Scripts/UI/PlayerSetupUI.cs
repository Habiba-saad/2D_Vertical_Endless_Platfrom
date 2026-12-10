using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class PlayerSetupUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject playerNamePanel;
    [SerializeField] private GameObject modeSelectionPanel;
    [SerializeField] private GameObject playerExpPanel;
    [SerializeField] private GameObject deviceConnectionPanel;
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Dropdowns")]
    [SerializeField] private TMP_Dropdown visionStatusDropdown;
    [SerializeField] private TMP_Dropdown gamingExpDropdown;
    [SerializeField] private TMP_Dropdown hapticExpDropdown;

    private GameMode selectedMode;

    public void SelectVisualMode()
    {
        selectedMode = GameMode.Visual;
    }

    public void SelectAccessibleMode()
    {
        selectedMode = GameMode.Accessible;
    }

    //public void ContinueModeSelection()
    //{
    //    PlayerProfileManager.SetMode(selectedMode);

    //    if (selectedMode == GameMode.Visual)
    //    {
    //        ShowPanel(mainMenuPanel);
    //    }
    //    else
    //    {
    //        ShowPanel(playerExpPanel);
    //    }
    //}
    public void ContinueModeSelection()
    {
        PlayerProfileManager.SetMode(selectedMode);

        if (selectedMode == GameMode.Visual)
        {
            SceneManager.LoadScene("GamePlay");
        }
        else
        {
            ShowPanel(playerExpPanel);
        }
    }
    public void SaveExperience()
    {
        VisionStatus vision = visionStatusDropdown.value switch
        {
            0 => VisionStatus.Blind,
            1 => VisionStatus.LowVision,
            _ => VisionStatus.Undisclosed
        };

        ExperienceLevel gaming =
            (ExperienceLevel)gamingExpDropdown.value;

        ExperienceLevel tactile =
            (ExperienceLevel)hapticExpDropdown.value;

        PlayerProfileManager.SetExperience(
            vision,
            gaming,
            tactile
        );

        ShowPanel(deviceConnectionPanel);
    }

    public void ShowMainMenu()
    {
        ShowPanel(mainMenuPanel);
    }
    public void ShowModeSelection()
    {
        ShowPanel(modeSelectionPanel);
    }

    public void ShowPlayerName()
    {
        ShowPanel(playerNamePanel);
    }

    public void ShowPlayerExperience()
    {
        ShowPanel(playerExpPanel);
    }

    private void ShowPanel(GameObject selectedPanel)
    {
        playerNamePanel.SetActive(
            selectedPanel == playerNamePanel);

        modeSelectionPanel.SetActive(
            selectedPanel == modeSelectionPanel);

        playerExpPanel.SetActive(
            selectedPanel == playerExpPanel);

        deviceConnectionPanel.SetActive(
            selectedPanel == deviceConnectionPanel);

        mainMenuPanel.SetActive(
            selectedPanel == mainMenuPanel);
    }
    public void ConnectDevice()
    {
        // Temporary bypass until hardware integration
        PlayerProfileManager.SetMode(GameMode.Accessible);

        Time.timeScale = 1f;

        SceneManager.LoadScene("GamePlay");
    }
}