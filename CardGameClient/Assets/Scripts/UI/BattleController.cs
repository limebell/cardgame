using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CardGame.Client.App;
using CardGame.Client.Battle;
using CardGame.Client.Cards;
using CardGame.Contracts.Battle;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class BattleController : MonoBehaviour
{
    private enum InputMode
    {
        Idle,
        CardSelected,
        AttackerSelected
    }

    [Header("Info")]
    [SerializeField] private TMP_Text _playerNameText;
    [SerializeField] private TMP_Text _opponentNameText;
    [SerializeField] private TMP_Text _playerHpText;
    [SerializeField] private TMP_Text _opponentHpText;
    [SerializeField] private TMP_Text _turnStatusText;
    [SerializeField] private TMP_Text _playerManaText;
    [SerializeField] private TMP_Text _opponentManaText;
    [SerializeField] private TMP_Text _statusMessageText;

    [Header("Board")]
    [SerializeField] private Transform _playerHandContainer;
    [SerializeField] private Transform _opponentHandContainer;
    [SerializeField] private Transform _playerBoardContainer;
    [SerializeField] private Transform _opponentBoardContainer;
    [SerializeField] private BattleCardView _cardViewPrefab;

    [Header("Actions")]
    [SerializeField] private Button _playCardButton;
    [SerializeField] private Button _endTurnButton;
    [SerializeField] private Button _surrenderButton;
    [SerializeField] private Button _opponentHeroButton;

    [Header("Game Result")]
    [SerializeField] private GameObject _gameResultPanel;
    [SerializeField] private TMP_Text _gameResultText;
    [SerializeField] private Button _returnToLobbyButton;

    private AppRoot _appRoot;
    private GameNetworkService _gameNetwork;
    private BattleStateResponse _state;
    private InputMode _inputMode = InputMode.Idle;
    private string _selectedCardInstanceId;
    private string _selectedAttackerInstanceId;
    private readonly List<BattleCardView> _spawnedViews = new();
    private IDisposable _battleStateSubscription;
    private IDisposable _battleEventSubscription;

    private void Awake()
    {
        _appRoot = FindObjectsByType<AppRoot>(FindObjectsSortMode.None).FirstOrDefault() ??
            throw new Exception("AppRoot not found");

        _gameNetwork = _appRoot.GameNetworkService;
    }

    private void Start()
    {
        CardDatabase.Load();

        _playerNameText.text = _appRoot.AuthService.Session.UserName;

        _playCardButton.onClick.AddListener(() => _ = SubmitSelectedCardAsync());
        _endTurnButton.onClick.AddListener(() => _ = SubmitEndTurnAsync());
        _surrenderButton.onClick.AddListener(() => _ = SubmitSurrenderAsync());
        _opponentHeroButton.onClick.AddListener(() => _ = SubmitHeroAttackAsync());
        _returnToLobbyButton.onClick.AddListener(ReturnToLobby);

        _battleStateSubscription = _gameNetwork.BattleStateReceived
            .ObserveOnMainThread()
            .Subscribe(RenderBattleState);

        _battleEventSubscription = _gameNetwork.BattleEventReceived
            .ObserveOnMainThread()
            .Subscribe(OnBattleEvent);

        UpdateActionButtons();
        _returnToLobbyButton.gameObject.SetActive(false);
        _turnStatusText.text = "전투 준비 중...";
        _gameResultPanel.SetActive(false);
        RenderBattleState(_gameNetwork.BattleState);
    }

    private void OnDestroy()
    {
        _battleStateSubscription?.Dispose();
        _battleEventSubscription?.Dispose();
        ClearBoardViews();
    }

    private void RenderBattleState(BattleStateResponse state)
    {
        if (state == null)
        {
            return;
        }

        _state = state;
        ClearSelection();
        ClearBoardViews();

        _opponentNameText.text = state.Opponent.UserName;
        _playerHpText.text = $"{state.You.Hp}";
        _opponentHpText.text = $"{state.Opponent.Hp}";
        _playerManaText.text = $"{state.You.Mana}/{state.You.MaxMana}";
        _opponentManaText.text = $"{state.Opponent.Mana}/{state.Opponent.MaxMana}";
        _turnStatusText.text = BuildTurnStatusText(state);

        var isMyTurn = state.Status == BattleStatus.InProgress && state.IsMyTurn;
        var isFinished = state.Status == BattleStatus.Finished;

        RenderHand(state.You.Hand, _playerHandContainer, faceDown: false);
        RenderOpponentHand(state.Opponent.HandCount, _opponentHandContainer);
        RenderBoard(state.You.Board, _playerBoardContainer, isPlayerBoard: true);
        RenderBoard(state.Opponent.Board, _opponentBoardContainer, isPlayerBoard: false);

        _playCardButton.gameObject.SetActive(!isFinished);
        _endTurnButton.gameObject.SetActive(isMyTurn);
        _surrenderButton.gameObject.SetActive(!isFinished);
        _opponentHeroButton.interactable = isMyTurn && _inputMode == InputMode.AttackerSelected;
        _returnToLobbyButton.gameObject.SetActive(isFinished);
        UpdateActionButtons();

        if (isFinished)
        {
            var isWinner = state.WinnerUserId == _appRoot.AuthService.Session.UserId;
            _statusMessageText.text = isWinner ? "승리!" : "패배...";
            _gameResultPanel.SetActive(true);
            _gameResultText.text = isWinner ? "승리!" : "패배...";
        }
    }

    private static string BuildTurnStatusText(BattleStateResponse state)
    {
        return state.Status switch
        {
            BattleStatus.Waiting => "상대를 기다리는 중...",
            BattleStatus.InProgress => state.IsMyTurn ? "내 턴" : "상대 턴",
            BattleStatus.Finished => "전투 종료",
            _ => string.Empty
        };
    }

    private void RenderHand(
        IReadOnlyList<HandCardResponse> hand,
        Transform container,
        bool faceDown)
    {
        foreach (var card in hand)
        {
            var view = CreateCardView(container);
            if (faceDown)
            {
                view.BindCardBack();
                continue;
            }

            view.BindHandCard(
                card,
                GetCardName(card.CardId),
                OnHandCardClicked);
        }
    }

    private void RenderOpponentHand(int handCount, Transform container)
    {
        for (var i = 0; i < handCount; i++)
        {
            CreateCardView(container).BindCardBack();
        }
    }

    private void RenderBoard(
        IReadOnlyList<BoardMinionResponse> board,
        Transform container,
        bool isPlayerBoard)
    {
        foreach (var minion in board)
        {
            var view = CreateCardView(container);
            view.BindMinion(
                minion,
                GetCardName(minion.CardId),
                clicked => OnMinionClicked(clicked, isPlayerBoard));
        }
    }

    private BattleCardView CreateCardView(Transform container)
    {
        var view = Instantiate(_cardViewPrefab, container);
        _spawnedViews.Add(view);
        return view;
    }

    private void ClearBoardViews()
    {
        foreach (var view in _spawnedViews)
        {
            if (view != null)
            {
                Destroy(view.gameObject);
            }
        }

        _spawnedViews.Clear();
    }

    private void OnHandCardClicked(BattleCardView view)
    {
        if (_state == null || _state.Status == BattleStatus.Finished)
        {
            return;
        }

        if (_selectedCardInstanceId == view.InstanceId)
        {
            ClearSelection();
            return;
        }

        _inputMode = InputMode.CardSelected;
        _selectedCardInstanceId = view.InstanceId;
        _selectedAttackerInstanceId = null;
        UpdateSelectionHighlights();
        UpdateActionButtons();
    }

    private void OnMinionClicked(BattleCardView view, bool isPlayerBoard)
    {
        if (_state == null || !_state.IsMyTurn || _state.Status != BattleStatus.InProgress)
        {
            return;
        }

        if (isPlayerBoard)
        {
            var minion = _state.You.Board.FirstOrDefault(
                boardMinion => boardMinion.InstanceId == view.InstanceId);

            if (minion == null || !minion.CanAttack)
            {
                return;
            }

            if (_selectedAttackerInstanceId == view.InstanceId)
            {
                ClearSelection();
                return;
            }

            _inputMode = InputMode.AttackerSelected;
            _selectedAttackerInstanceId = view.InstanceId;
            _selectedCardInstanceId = null;
            UpdateSelectionHighlights();
            UpdateActionButtons();
            _opponentHeroButton.interactable = true;
            return;
        }

        if (_inputMode != InputMode.AttackerSelected)
        {
            return;
        }

        _ = SubmitMinionAttackAsync(view.InstanceId);
    }

    private void UpdateSelectionHighlights()
    {
        foreach (var view in _spawnedViews)
        {
            var isSelected =
                view.InstanceId == _selectedCardInstanceId ||
                view.InstanceId == _selectedAttackerInstanceId;

            view.SetSelected(isSelected);
        }
    }

    private void ClearSelection()
    {
        _inputMode = InputMode.Idle;
        _selectedCardInstanceId = null;
        _selectedAttackerInstanceId = null;
        UpdateSelectionHighlights();
        UpdateActionButtons();
        _opponentHeroButton.interactable = false;
    }

    private void UpdateActionButtons()
    {
        _playCardButton.interactable = CanPlaySelectedCard();
        _endTurnButton.interactable =
            _state != null &&
            _state.Status == BattleStatus.InProgress &&
            _state.IsMyTurn;
    }

    private bool CanPlaySelectedCard()
    {
        if (string.IsNullOrEmpty(_selectedCardInstanceId))
        {
            return false;
        }

        return GetPlayCardGlobalBlockReason() == null;
    }

    private string GetPlayCardGlobalBlockReason()
    {
        if (_state == null)
        {
            return "전투 상태를 불러올 수 없습니다.";
        }

        if (_state.Status != BattleStatus.InProgress)
        {
            return "지금은 카드를 낼 수 없습니다.";
        }

        if (!_state.IsMyTurn)
        {
            return "내 턴이 아닙니다.";
        }

        return null;
    }

    private string GetPlayCardBlockReason(HandCardResponse card)
    {
        var globalBlockReason = GetPlayCardGlobalBlockReason();
        if (globalBlockReason != null)
        {
            return globalBlockReason;
        }

        if (_state.You.Mana < card.Cost)
        {
            return "마나가 부족합니다.";
        }

        if (_state.You.Board.Count >= 7)
        {
            return "보드가 가득 찼습니다.";
        }

        return null;
    }

    private async Task SubmitSelectedCardAsync()
    {
        if (string.IsNullOrEmpty(_selectedCardInstanceId) || _state == null)
        {
            return;
        }

        var card = _state.You.Hand.FirstOrDefault(
            handCard => handCard.InstanceId == _selectedCardInstanceId);

        if (card == null)
        {
            _statusMessageText.text = "선택한 카드를 찾을 수 없습니다.";
            return;
        }

        var blockReason = GetPlayCardBlockReason(card);
        if (blockReason != null)
        {
            _statusMessageText.text = blockReason;
            return;
        }

        try
        {
            await _gameNetwork.PlayCardAsync(_selectedCardInstanceId);
            _statusMessageText.text = "카드를 냈습니다.";
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            _statusMessageText.text = "카드를 낼 수 없습니다.";
        }
    }

    private async Task SubmitMinionAttackAsync(string targetMinionInstanceId)
    {
        if (string.IsNullOrEmpty(_selectedAttackerInstanceId))
        {
            return;
        }

        try
        {
            await _gameNetwork.AttackAsync(
                _selectedAttackerInstanceId,
                targetMinionInstanceId);
            _statusMessageText.text = "하수인을 공격했습니다.";
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            _statusMessageText.text = "공격할 수 없습니다.";
        }
    }

    private async Task SubmitHeroAttackAsync()
    {
        if (string.IsNullOrEmpty(_selectedAttackerInstanceId))
        {
            return;
        }

        try
        {
            await _gameNetwork.AttackAsync(_selectedAttackerInstanceId, null);
            _statusMessageText.text = "상대 영웅을 공격했습니다.";
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            _statusMessageText.text = "공격할 수 없습니다.";
        }
    }

    private async Task SubmitEndTurnAsync()
    {
        try
        {
            await _gameNetwork.EndTurnAsync();
            _statusMessageText.text = "턴을 종료했습니다.";
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            _statusMessageText.text = "턴을 종료할 수 없습니다.";
        }
    }

    private async Task SubmitSurrenderAsync()
    {
        try
        {
            await _gameNetwork.SurrenderAsync();
            _statusMessageText.text = "항복했습니다.";
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            _statusMessageText.text = "항복할 수 없습니다.";
        }
    }

    private void OnBattleEvent(BattleEventResponse battleEvent)
    {
        _statusMessageText.text = battleEvent.Type switch
        {
            BattleEventType.CardPlayed => "카드가 플레이되었습니다.",
            BattleEventType.MinionAttacked => "하수인이 공격했습니다.",
            BattleEventType.HeroAttacked => "영웅이 공격받았습니다.",
            BattleEventType.MinionDied => "하수인이 파괴되었습니다.",
            BattleEventType.TurnEnded => "턴이 종료되었습니다.",
            BattleEventType.BattleFinished => "전투가 종료되었습니다.",
            _ => string.Empty
        };
        RenderBattleState(_gameNetwork.BattleState);
    }

    private static string GetCardName(int cardId)
    {
        var card = CardDatabase.Cards.FirstOrDefault(c => c.id == cardId);
        return card?.name ?? $"Card {cardId}";
    }

    public async void ReturnToLobby()
    {
        await _gameNetwork.DisconnectAsync();
        SceneManager.LoadScene(SceneNames.Lobby);
    }
}
