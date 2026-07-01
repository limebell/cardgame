using System;
using System.Collections.Generic;
using CardGame.Client.Cards;
using CardGame.Client.Network;
using UnityEngine;
using UnityEngine.SceneManagement;
using CardGame.Client.App;
using TMPro;
using CardGame.Client.Auth;
using CardGame.Client.User;
using CardGame.Client.Battle;

public sealed class AppRoot : MonoBehaviour
{
    private const string _baseUrl = "http://localhost:5122";
    [SerializeField] private TMP_Text _statusText;
    public static AppRoot Instance { get; private set; }
    public AuthService AuthService { get; private set; }
    public PlayerStateService PlayerStateService { get; private set; }
    public GameNetworkService GameNetworkService { get; private set; }

    private readonly Queue<Action> _mainThreadQueue = new();

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void EnqueueMainThread(Action action)
    {
        lock (_mainThreadQueue)
        {
            _mainThreadQueue.Enqueue(action);
        }
    }

    private void Update()
    {
        lock (_mainThreadQueue)
        {
            while (_mainThreadQueue.Count > 0)
            {
                _mainThreadQueue.Dequeue().Invoke();
            }
        }
    }

    private async void Start()
    {
        try
        {
            SetStatus("Initializing...");

            var apiClient = new ApiClient(_baseUrl);
            var checker = new CardManifestChecker(apiClient);

            SetStatus("Checking card data...");

            var valid = await checker.CheckAsync();

            if (!valid)
            {
                SetStatus("Card data mismatch. Update required.");
                return;
            }

            SetStatus("Card data verified.");

            AuthService = new AuthService(apiClient);
            PlayerStateService = new PlayerStateService(new UserApi(apiClient));

            var gameHubClient = new GameHubClient(_baseUrl);
            GameNetworkService = new GameNetworkService(gameHubClient);

            SceneManager.LoadScene(SceneNames.Title);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            SetStatus("Server connection failed.");
        }
    }

    private void SetStatus(string message)
    {
        if (_statusText != null)
        {
            _statusText.text = message;
        }

        Debug.Log(message);
    }
}