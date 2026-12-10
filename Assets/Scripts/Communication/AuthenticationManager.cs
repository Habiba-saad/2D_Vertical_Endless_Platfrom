using System;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;

public class AuthenticationManager : MonoBehaviour
{
    public static AuthenticationManager Instance
    { get; private set; }

    public bool IsAuthenticated =>
        AuthenticationService.Instance.IsSignedIn;

    public event Action Authenticated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private async void Start()
    {
        try
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance
                    .SignInAnonymouslyAsync();
            }

            Debug.Log("Authentication Successful");

            Debug.Log("Player ID: " +
                AuthenticationService.Instance.PlayerId);

            Authenticated?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("Authentication Failed: " + e.Message);
        }
    }
}