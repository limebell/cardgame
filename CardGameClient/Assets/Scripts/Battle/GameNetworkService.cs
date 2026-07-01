using System;
using System.Threading.Tasks;
using CardGame.Client.Network;
using CardGame.Contracts.Battle;
using R3;

namespace CardGame.Client.Battle
{
    public sealed class GameNetworkService : IAsyncDisposable
    {
        private readonly GameHubClient _hubClient;
        private readonly Subject<string> _matchFound = new();
        private readonly Subject<Unit> _matchmakingStarted = new();
        private readonly Subject<BattleEventResponse> _battleEventReceived = new();
        private readonly Subject<BattleStateResponse> _battleStateReceived = new();

        public bool IsInitialized => _hubClient.IsInitialized;

        public bool IsConnected => _hubClient.IsConnected;

        public Observable<string> MatchFound => _matchFound;

        public Observable<Unit> MatchmakingStarted => _matchmakingStarted;

        public BattleStateResponse BattleState { get; private set; }

        public Observable<BattleEventResponse> BattleEventReceived => _battleEventReceived;

        public Observable<BattleStateResponse> BattleStateReceived => _battleStateReceived;

        public GameNetworkService(GameHubClient hubClient)
        {
            _hubClient = hubClient;
            _hubClient.MatchFound += battleId => _matchFound.OnNext(battleId);
            _hubClient.MatchmakingStarted += () => _matchmakingStarted.OnNext(Unit.Default);
            _hubClient.BattleStateReceived += state =>
            {
                BattleState = state;
                _battleStateReceived.OnNext(state);
            };
            _hubClient.BattleEventReceived += battleEvent => _battleEventReceived.OnNext(battleEvent);
        }

        public void Initialize(Func<Task<string>> accessTokenProvider)
        {
            _hubClient.Initialize(accessTokenProvider);
        }

        public Task ConnectAsync()
        {
            return _hubClient.ConnectAsync();
        }

        public Task DisconnectAsync()
        {
            return _hubClient.DisconnectAsync();
        }

        public Task FindMatchAsync()
        {
            return _hubClient.FindMatchAsync();
        }

        public Task CancelMatchmakingAsync()
        {
            return _hubClient.CancelMatchmakingAsync();
        }

        public Task JoinBattleAsync(string battleId)
        {
            return _hubClient.JoinBattleAsync(battleId);
        }

        public Task PlayCardAsync(string cardInstanceId)
        {
            return _hubClient.PlayCardAsync(cardInstanceId);
        }

        public Task AttackAsync(string attackerInstanceId, string targetMinionInstanceId = null)
        {
            return _hubClient.AttackAsync(attackerInstanceId, targetMinionInstanceId);
        }

        public Task EndTurnAsync()
        {
            return _hubClient.EndTurnAsync();
        }

        public Task SurrenderAsync()
        {
            return _hubClient.SurrenderAsync();
        }

        public async ValueTask DisposeAsync()
        {
            _matchFound.Dispose();
            _matchmakingStarted.Dispose();
            _battleEventReceived.Dispose();
            _battleStateReceived.Dispose();
            await _hubClient.DisposeAsync();
        }
    }
}
