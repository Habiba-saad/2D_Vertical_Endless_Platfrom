[System.Serializable]
public class JumpData
{
    // Player information
    public string playerID;
    public string sessionID;
    public string visionStatus;
    public string feedbackMode;
    public string gamingExperience;
    public string tactileExperience;

    // Jump information
    public int jumpID;
    public int startPlatformID;
    public int landedPlatformID;

    // Game design parameters
    public float moveSpeed;
    public float acceleration;
    public float deceleration;
    public float jumpForce;
    public float gravityScale;
    public float airControl;

    public float minVerticalGap;
    public float maxVerticalGap;
    public float maxHorizontalGap;

    // Platform information
    public float platformWidth;
    public float horizontalGap;
    public float verticalGap;

    // Player performance
    public float airtime;
    public float timeBetweenJumps;
    public int directionChanges;
    public int score;

    // Outcome
    public string outcome;
    public int success;
}