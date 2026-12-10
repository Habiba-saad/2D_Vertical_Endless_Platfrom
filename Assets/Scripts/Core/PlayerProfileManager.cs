using UnityEngine;

public static class PlayerProfileManager
{
    public static GameMode SelectedMode { get; private set; }
    = GameMode.Accessible;

    public static VisionStatus Vision { get; private set; }
        = VisionStatus.Undisclosed;

    public static ExperienceLevel GamingExperience { get; private set; }
        = ExperienceLevel.Undisclosed;

    public static ExperienceLevel TactileExperience { get; private set; }
        = ExperienceLevel.Undisclosed;

    public static void SetMode(GameMode mode)
    {
        SelectedMode = mode;
    }

    public static void SetExperience(
        VisionStatus vision,
        ExperienceLevel gaming,
        ExperienceLevel tactile)
    {
        Vision = vision;
        GamingExperience = gaming;
        TactileExperience = tactile;
    }
}