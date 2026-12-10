using System.IO;
using System.Globalization;
using UnityEngine;

public class CSVExporter : MonoBehaviour
{
    private string filePath;

    private void Awake()
    {
        filePath = Path.Combine(
            Application.persistentDataPath,
            "GameplayDataset.csv"
        );

        InitializeFile();

        Debug.Log("Dataset Path: " + filePath);
    }

    private void InitializeFile()
    {
        if (File.Exists(filePath))
            return;

        string header =
            "PlayerID,SessionID,VisionStatus," +
            "FeedbackMode,GamingExperience,TactileExperience," +
            "JumpID,StartPlatformID,LandedPlatformID," +
            "MoveSpeed,Acceleration,Deceleration," +
            "JumpForce,GravityScale,AirControl," +
            "MinVerticalGap,MaxVerticalGap,MaxHorizontalGap," +
            "PlatformWidth,HorizontalGap,VerticalGap," +
            "Airtime,TimeBetweenJumps,DirectionChanges," +
            "Score,Outcome,Success";

        File.WriteAllText(
            filePath,
            header + "\n"
        );
    }

    public void ExportJump(JumpData data)
    {
        string row = string.Join(",", new string[]
        {
            Escape(data.playerID),
            Escape(data.sessionID),
            data.visionStatus,
            data.feedbackMode,
            data.gamingExperience,
            data.tactileExperience,

            data.jumpID.ToString(),
            data.startPlatformID.ToString(),
            data.landedPlatformID.ToString(),

            Format(data.moveSpeed),
            Format(data.acceleration),
            Format(data.deceleration),
            Format(data.jumpForce),
            Format(data.gravityScale),
            Format(data.airControl),

            Format(data.minVerticalGap),
            Format(data.maxVerticalGap),
            Format(data.maxHorizontalGap),

            Format(data.platformWidth),
            Format(data.horizontalGap),
            Format(data.verticalGap),

            Format(data.airtime),
            Format(data.timeBetweenJumps),
            data.directionChanges.ToString(),

            data.score.ToString(),
            data.outcome,
            data.success.ToString()
        });

        File.AppendAllText(filePath, row + "\n");

        Debug.Log("Jump data exported successfully.");
    }

    private string Format(float value)
    {
        return value.ToString(
            "F3",
            CultureInfo.InvariantCulture
        );
    }

    private string Escape(string value)
    {
        return "\"" +
            (value ?? "").Replace("\"", "\"\"") +
            "\"";
    }

    public void OpenDatasetFolder()
    {
        Application.OpenURL(
            Application.persistentDataPath
        );
    }
}