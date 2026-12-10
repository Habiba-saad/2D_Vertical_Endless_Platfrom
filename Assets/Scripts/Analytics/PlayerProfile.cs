using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;

public enum VisionStatus
{
    Sighted,
    LowVision,
    Blind,
    Undisclosed
}

public enum FeedbackMode
{
    Visual,
    Tactile,
    Audio,
    VisualAndTactile,
    TactileAndAudio
}

public enum ExperienceLevel
{
    Beginner,
    Intermediate,
    Advanced,
    Undisclosed
}

public class PlayerProfile : MonoBehaviour
{
    public string playerID;

    public VisionStatus visionStatus;
    public FeedbackMode feedbackMode;

    public ExperienceLevel gamingExperience;
    public ExperienceLevel tactileExperience;

    public GameMode Mode { get; private set; }

    private void Awake()
    {
        Mode = PlayerProfileManager.SelectedMode;

        if (UnityServices.State ==
            ServicesInitializationState.Initialized &&
            AuthenticationService.Instance.IsSignedIn)
        {
            playerID =
                AuthenticationService.Instance.PlayerId;
        }
        else
        {
            playerID = System.Guid.NewGuid().ToString("N");
        }

        if (Mode == GameMode.Accessible)
        {
            visionStatus = PlayerProfileManager.Vision;

            gamingExperience =
                PlayerProfileManager.GamingExperience;

            tactileExperience =
                PlayerProfileManager.TactileExperience;
        }
        else
        {
            visionStatus = VisionStatus.Undisclosed;
            gamingExperience = ExperienceLevel.Undisclosed;
            tactileExperience = ExperienceLevel.Undisclosed;
        }

        // Currently only visual gameplay is implemented.
        feedbackMode = FeedbackMode.Visual;
    }
}