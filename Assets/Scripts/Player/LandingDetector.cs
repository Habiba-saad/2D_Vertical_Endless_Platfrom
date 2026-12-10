using System;
using UnityEngine;

public class LandingDetector : MonoBehaviour
{
    [SerializeField] private LayerMask landingLayers;

    public Platform CurrentPlatform { get; private set; }

    public event Action<Platform> Landed;

    public event Action<Collider2D> SurfaceLanded;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        int objectLayer = collision.gameObject.layer;

        if ((landingLayers.value & (1 << objectLayer)) == 0)
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                RegisterLanding(collision);
                break;
            }
        }
    }

    private void RegisterLanding(Collision2D collision)
    {
        CurrentPlatform =
            collision.gameObject.GetComponent<Platform>();

        if (CurrentPlatform != null)
        {
            Landed?.Invoke(CurrentPlatform);
        }

        SurfaceLanded?.Invoke(collision.collider);
    }
}