using UnityEngine;

public class Platform : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider2D platformCollider;

    [SerializeField] private SpriteRenderer left;
    [SerializeField] private SpriteRenderer middle;
    [SerializeField] private SpriteRenderer right;

    public int PlatformID { get; private set; }
    public float Width => platformCollider.bounds.size.x;
    public Vector2 Position => transform.position;
    public Bounds Bounds => platformCollider.bounds;
    public bool IsVisited { get; private set; }

    public void Initialize(int id, Vector2 position, float width)
    {
        PlatformID = id;
        transform.position = position;

        SetWidth(width);

        IsVisited = false;
    }

    private void SetWidth(float width)
    {
        float leftWidth = left.sprite.bounds.size.x;
        float rightWidth = right.sprite.bounds.size.x;

        width = Mathf.Max(
            width, leftWidth + rightWidth + 0.01f
        );

        float middleWidth =
            width - leftWidth - rightWidth;

        // Resize the middle part
        middle.size = new Vector2(
            middleWidth,
            middle.sprite.bounds.size.y
        );

        // Position the left part
        left.transform.localPosition = new Vector3(
            -width / 2f + leftWidth / 2f,
            0, 0
        );

        // Position the right part
        right.transform.localPosition = new Vector3(
            width / 2f - rightWidth / 2f,
            0, 0
        );

        // Position the middle part
        middle.transform.localPosition = new Vector3(
            (leftWidth - rightWidth) / 2f,
            0, 0
        );

        // Update collider
        platformCollider.size = new Vector2(
            width,
            platformCollider.size.y
        );
    }

    public void MarkAsVisited()
    {
        IsVisited = true;
    }

    public void ResetPlatform()
    {
        PlatformID = -1;
        IsVisited = false;
    }
}