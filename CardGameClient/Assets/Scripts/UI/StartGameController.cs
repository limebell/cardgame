using System;
using System.Linq;
using System.Threading.Tasks;
using CardGame.Client.App;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartGameController : MonoBehaviour
{
    [SerializeField] private Button _startGameButton;
    [SerializeField] private GameObject _matchingPanel;
    [SerializeField] private TMP_Text _matchingStatusText;

    private AppRoot _appRoot;
    private bool _isMatching;
    private IDisposable _matchmakingSubscription;
    private IDisposable _matchFoundSubscription;
    private int _elapsedSeconds;
    private float _nextMatchingTickTime;

    private void Awake()
    {
        _appRoot = FindObjectsByType<AppRoot>(FindObjectsSortMode.None).FirstOrDefault() ??
            throw new Exception("AppRoot not found");
    }

    private void Start()
    {
        _startGameButton.onClick.AddListener(OnStartGameButtonClicked);

        var gameNetwork = _appRoot.GameNetworkService;
        _matchmakingSubscription = gameNetwork.MatchmakingStarted
            .ObserveOnMainThread()
            .Subscribe(_ => OnMatchmakingStarted());

        _matchFoundSubscription = gameNetwork.MatchFound
            .ObserveOnMainThread()
            .Subscribe(battleId => _ = OnMatchFoundAsync(battleId));

        ResetMatchingUi();
    }

    private void OnDestroy()
    {
        _matchmakingSubscription?.Dispose();
        _matchFoundSubscription?.Dispose();
    }

    private void Update()
    {
        if (!_isMatching || Time.time < _nextMatchingTickTime)
        {
            return;
        }

        _nextMatchingTickTime = Time.time + 1f;
        _matchingStatusText.text = $"매칭 중... {++_elapsedSeconds}초";
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    private void OnStartGameButtonClicked()
    {
        if (!_isMatching)
        {
            _ = StartMatchingAsync();
        }
        else
        {
            _ = StopMatchingAsync();
        }
    }

    private async Task StartMatchingAsync()
    {
        var gameNetwork = _appRoot.GameNetworkService;

        _startGameButton.interactable = false;

        try
        {
            await gameNetwork.ConnectAsync();
            await gameNetwork.FindMatchAsync();
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            await gameNetwork.DisconnectAsync();
            ResetMatchingUi();
        }
    }

    private async Task StopMatchingAsync()
    {
        var gameNetwork = _appRoot.GameNetworkService;

        try
        {
            if (gameNetwork.IsConnected)
            {
                await gameNetwork.CancelMatchmakingAsync();
            }
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
        finally
        {
            await gameNetwork.DisconnectAsync();
            _isMatching = false;
            ResetMatchingUi();
        }
    }

    private void OnMatchmakingStarted()
    {
        _isMatching = true;
        _startGameButton.interactable = true;
        _startGameButton.GetComponentInChildren<TMP_Text>().text = "매칭 취소";
        _matchingPanel.SetActive(true);
        StartMatchingTimer();
    }

    private async Task OnMatchFoundAsync(string battleId)
    {
        if (!_isMatching)
        {
            return;
        }

        _isMatching = false;
        ResetMatchingUi();

        try
        {
            await _appRoot.GameNetworkService.JoinBattleAsync(battleId);
            SceneManager.LoadScene(SceneNames.Battle);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            await _appRoot.GameNetworkService.DisconnectAsync();
        }
    }

    private void StartMatchingTimer()
    {
        _elapsedSeconds = 0;
        _nextMatchingTickTime = Time.time + 1f;
        _matchingStatusText.text = "매칭 중... 0초";
    }

    private void StopMatchingTimer()
    {
        _nextMatchingTickTime = float.MaxValue;
    }

    private void ResetMatchingUi()
    {
        _startGameButton.interactable = true;
        _startGameButton.GetComponentInChildren<TMP_Text>().text = "매칭 시작";
        _matchingPanel.SetActive(false);
        _matchingStatusText.text = string.Empty;
        StopMatchingTimer();
    }
}
