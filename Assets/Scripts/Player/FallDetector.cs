using System;
using UnityEngine;

public class FallDetector : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;
    [SerializeField] private float fallMargin = 1f;

    private bool hasFallen;

    public event Action Fallen;

    private void Update()
    {
        if (hasFallen)
            return;

        float cameraBottom =
            gameCamera.transform.position.y
            - gameCamera.orthographicSize;

        if (transform.position.y < cameraBottom - fallMargin)
        {
            hasFallen = true;

            Fallen?.Invoke();
        }
    }
}