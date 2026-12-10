using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerSettings",
    menuName = "Game/Player Settings")]
public class PlayerSettings : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed = 4f;
    public float acceleration = 20f;
    public float deceleration = 20f;

    [Header("Jump")]
    public float jumpForce = 10f;
    public float gravityScale = 2f;

    [Range(0f, 1f)]
    public float airControl = 0.8f;

    [Header("Jump Assistance")]
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.1f;
}