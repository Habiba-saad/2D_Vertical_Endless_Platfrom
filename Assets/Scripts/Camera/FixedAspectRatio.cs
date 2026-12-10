using UnityEngine;

[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(-1000)]
public class FixedAspectRatio : MonoBehaviour
{
    [SerializeField] private float targetWidth = 3f;
    [SerializeField] private float targetHeight = 4f;

    private Camera gameCamera;
    private int lastWidth;
    private int lastHeight;

    private void Awake()
    {
        gameCamera = GetComponent<Camera>();
        ApplyAspectRatio();
    }

    private void Update()
    {
        if (Screen.width != lastWidth ||
            Screen.height != lastHeight)
        {
            ApplyAspectRatio();
        }
    }

    private void ApplyAspectRatio()
    {
        if (Screen.width <= 0 || Screen.height <= 0)
            return;

        float targetAspect =
            targetWidth / targetHeight;

        float windowAspect =
            (float)Screen.width / Screen.height;

        float scaleHeight =
            windowAspect / targetAspect;

        if (scaleHeight < 1f)
        {
            gameCamera.rect = new Rect(
                0f,
                (1f - scaleHeight) / 2f,
                1f,
                scaleHeight
            );
        }
        else
        {
            float scaleWidth = 1f / scaleHeight;

            gameCamera.rect = new Rect(
                (1f - scaleWidth) / 2f,
                0f,
                scaleWidth,
                1f
            );
        }

        gameCamera.aspect = targetAspect;

        lastWidth = Screen.width;
        lastHeight = Screen.height;
    }
}