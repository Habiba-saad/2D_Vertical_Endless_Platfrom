using UnityEngine;
using UnityEngine.Tilemaps;

public class InfiniteSideWalls : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera gameCamera;
    [SerializeField] private Tilemap wallTilemap;

    [Header("Tiles")]
    [SerializeField] private TileBase leftTile;
    [SerializeField] private TileBase rightTile;
    [SerializeField] private TileBase groundTile;

    [Header("Wall Settings")]
    [SerializeField] private int leftColumn = -8;
    [SerializeField] private int rightColumn = 7;
    [SerializeField] private float extraHeight = 2f;

    [Header("Ground Settings")]
    [SerializeField] private int groundRow = -10;
    [SerializeField] private int groundThickness = 1;

    private int previousBottom = int.MinValue;
    private int previousTop = int.MinValue;

    private void Start()
    {
        GenerateGround();
        UpdateWalls();
    }

    private void LateUpdate()
    {
        UpdateWalls();
    }

    private void GenerateGround()
    {
        for (int x = leftColumn + 1; x < rightColumn; x++)
        {
            for (int y = 0; y < groundThickness; y++)
            {
                PlaceTile(
                    new Vector3Int(x, groundRow - y, 0),
                    groundTile,
                    0f
                );
            }
        }
    }

    private void UpdateWalls()
    {
        float cameraY = gameCamera.transform.position.y;
        float halfHeight = gameCamera.orthographicSize;

        int bottom = wallTilemap.WorldToCell(
            new Vector3(0, cameraY - halfHeight - extraHeight, 0)
        ).y;

        int top = wallTilemap.WorldToCell(
            new Vector3(0, cameraY + halfHeight + extraHeight, 0)
        ).y;

        if (bottom == previousBottom &&
            top == previousTop)
            return;

        // Remove only old wall tiles
        if (previousBottom != int.MinValue)
        {
            for (int y = previousBottom; y <= previousTop; y++)
            {
                if (y < bottom || y > top)
                {
                    wallTilemap.SetTile(
                        new Vector3Int(leftColumn, y, 0),
                        null
                    );

                    wallTilemap.SetTile(
                        new Vector3Int(rightColumn, y, 0),
                        null
                    );
                }
            }
        }

        // Generate visible walls
        for (int y = bottom; y <= top; y++)
        {
            if (previousBottom != int.MinValue &&
                y >= previousBottom &&
                y <= previousTop)
                continue;

            PlaceTile(
                new Vector3Int(leftColumn, y, 0),
                leftTile,
                -90f
            );

            PlaceTile(
                new Vector3Int(rightColumn, y, 0),
                rightTile,
                90f
            );
        }

        previousBottom = bottom;
        previousTop = top;
    }

    private void PlaceTile(
        Vector3Int position,
        TileBase tile,
        float rotation)
    {
        wallTilemap.SetTile(position, tile);

        wallTilemap.SetTileFlags(
            position,
            TileFlags.None
        );

        wallTilemap.SetTransformMatrix(
            position,
            Matrix4x4.Rotate(
                Quaternion.Euler(0, 0, rotation)
            )
        );
    }
}