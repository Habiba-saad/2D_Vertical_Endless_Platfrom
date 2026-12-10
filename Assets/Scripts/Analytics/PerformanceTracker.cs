using System;
using UnityEngine;

public class PerformanceTracker : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private PlayerProfile profile;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private LandingDetector landingDetector;
    [SerializeField] private FallDetector fallDetector;

    [Header("Settings")]
    [SerializeField] private PlayerSettings playerSettings;
    [SerializeField] private PlatformSettings platformSettings;

    [Header("Systems")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private CSVExporter csvExporter;

    private string sessionID;
    private int jumpCount;

    private JumpData currentJump;

    private float jumpStartTime;
    private float lastJumpTime;

    private Vector2 jumpStartPosition;
    private Vector2 startPlatformPosition;

    private int lastDirection;

    private bool sessionEnded;

    private void Awake()
    {
        sessionID = Guid.NewGuid().ToString("N");
    }

    private void OnEnable()
    {
        playerJump.Jumped += RecordJump;
        landingDetector.SurfaceLanded += RecordLanding;
        fallDetector.Fallen += RecordFall;
    }

    private void OnDisable()
    {
        playerJump.Jumped -= RecordJump;
        landingDetector.SurfaceLanded -= RecordLanding;
        fallDetector.Fallen -= RecordFall;
    }

    private void Update()
    {
        if (currentJump != null && !sessionEnded)
        {
            TrackDirectionChanges();
        }
    }

    private void RecordJump()
    {
        if (PlayerProfileManager.SelectedMode != GameMode.Accessible)
            return;

        if (sessionEnded || currentJump != null)
            return;

        jumpCount++;

        jumpStartTime = Time.time;
        jumpStartPosition = player.position;

        Platform startPlatform =
            landingDetector.CurrentPlatform;

        startPlatformPosition = startPlatform != null
            ? startPlatform.Position
            : jumpStartPosition;

        currentJump = new JumpData
        {
            playerID = profile.playerID,
            sessionID = sessionID,

            visionStatus = profile.visionStatus.ToString(),
            feedbackMode = profile.feedbackMode.ToString(),

            gamingExperience =
                profile.gamingExperience.ToString(),

            tactileExperience =
                profile.tactileExperience.ToString(),

            jumpID = jumpCount,

            startPlatformID = startPlatform != null
                ? startPlatform.PlatformID
                : -1,

            landedPlatformID = -1,

            moveSpeed = playerSettings.moveSpeed,
            acceleration = playerSettings.acceleration,
            deceleration = playerSettings.deceleration,
            jumpForce = playerSettings.jumpForce,
            gravityScale = playerSettings.gravityScale,
            airControl = playerSettings.airControl,

            minVerticalGap =
                platformSettings.minVerticalGap,

            maxVerticalGap =
                platformSettings.maxVerticalGap,

            maxHorizontalGap =
                platformSettings.maxHorizontalGap,

            platformWidth = float.NaN,
            horizontalGap = float.NaN,
            verticalGap = float.NaN,

            timeBetweenJumps = jumpCount == 1
                ? float.NaN
                : Time.time - lastJumpTime,

            directionChanges = 0
        };

        lastJumpTime = Time.time;

        lastDirection = 0;

        TrackDirectionChanges();
    }

    private void TrackDirectionChanges()
    {
        float input = inputHandler.MovementInput;

        if (Mathf.Abs(input) < 0.01f)
            return;

        int direction = input > 0f ? 1 : -1;

        if (lastDirection != 0 &&
            direction != lastDirection)
        {
            currentJump.directionChanges++;
        }

        lastDirection = direction;
    }

    private void RecordLanding(Collider2D surface)
    {
        if (currentJump == null || sessionEnded)
            return;

        Platform platform =
            surface.GetComponent<Platform>();

        currentJump.airtime =
            Time.time - jumpStartTime;

        currentJump.landedPlatformID =
            platform != null ? platform.PlatformID : -1;

        currentJump.platformWidth =
            surface.bounds.size.x;

        currentJump.horizontalGap = Mathf.Abs(
            surface.bounds.center.x -
            startPlatformPosition.x
        );

        currentJump.verticalGap =
            surface.bounds.center.y -
            startPlatformPosition.y;

        float heightDifference =
            player.position.y - jumpStartPosition.y;

        if (heightDifference > 0.2f)
        {
            currentJump.outcome = "Success";
            currentJump.success = 1;
        }
        else if (heightDifference < -0.2f)
        {
            currentJump.outcome = "Fall";
            currentJump.success = 0;
        }
        else
        {
            currentJump.outcome = "NoProgress";
            currentJump.success = 0;
        }

        CompleteJump();
    }

    private void RecordFall()
    {
        if (currentJump != null)
        {
            currentJump.airtime =
                Time.time - jumpStartTime;

            currentJump.outcome = "Death";
            currentJump.success = 0;

            CompleteJump();
        }

        sessionEnded = true;

        Debug.Log("Gameplay session ended.");
    }

    private void CompleteJump()
    {
        currentJump.score = scoreManager.Score;

        csvExporter.ExportJump(currentJump);

        currentJump = null;
    }
}