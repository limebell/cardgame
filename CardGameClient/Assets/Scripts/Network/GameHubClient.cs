using System;
using System.Threading.Tasks;
using CardGame.Contracts.Battle;
using Microsoft.AspNetCore.SignalR.Client;
using UnityEngine;

namespace CardGame.Client.Network
{
    public sealed class GameHubClient : IAsyncDisposable
    {
        private readonly string _baseUrl;
        private HubConnection _connection;

        public bool IsInitialized => _connection != null;

        public bool IsConnected =>
            _connection?.State == HubConnectionState.Connected;

        public event Action<string> MatchFound;
        public event Action MatchmakingStarted;

        public event Action<BattleStateResponse> BattleStateReceived;
        public event Action<BattleEventResponse> BattleEventReceived;

        public GameHubClient(string baseUrl)
        {
            _baseUrl = baseUrl;
        }

        public void Initialize(Func<Task<string>> accessTokenProvider)
        {
            if (_connection != null)
            {
                throw new InvalidOperationException(
                    "GameHubClient is already initialized.");
            }

            _connection = new HubConnectionBuilder()
                .WithUrl(
                    $"{_baseUrl}/hub/game",
                    options =>
                    {
                        options.AccessTokenProvider = accessTokenProvider;
                        options.Headers.Add("Client-Version", Application.version);
                    })
                .WithAutomaticReconnect()
                .Build();

            RegisterHandlers();
        }

        public async Task ConnectAsync()
        {
            if (_connection == null)
            {
                throw new InvalidOperationException(
                    "GameHubClient is not initialized.");
            }

            if (_connection.State == HubConnectionState.Connected ||
                _connection.State == HubConnectionState.Connecting)
            {
                return;
            }

            await _connection.StartAsync();
        }

        public async Task DisconnectAsync()
        {
            if (_connection == null)
            {
                return;
            }

            if (_connection.State == HubConnectionState.Disconnected)
            {
                return;
            }

            await _connection.StopAsync();
        }

        private void RegisterHandlers()
        {
            _connection!.On<string>(
                "MatchFound",
                battleId =>
                {
                    MatchFound?.Invoke(battleId);
                });

            _connection.On(
                "MatchmakingStarted",
                () =>
                {
                    MatchmakingStarted?.Invoke();
                });

            _connection.On<BattleStateResponse>(
                "BattleState",
                battleState =>
                {
                    BattleStateReceived?.Invoke(battleState);
                });

            _connection.On<BattleEventResponse>(
                "BattleEvent",
                battleEvent =>
                {
                    BattleEventReceived?.Invoke(battleEvent);
                });
        }

        public Task FindMatchAsync()
        {
            return _connection!.InvokeAsync("FindMatch");
        }

        public Task CancelMatchmakingAsync()
        {
            return _connection!.InvokeAsync("CancelMatchmaking");
        }

        public Task JoinBattleAsync(string battleId)
        {
            return _connection!.InvokeAsync("JoinBattle", battleId);
        }

        public Task PlayCardAsync(string cardInstanceId)
        {
            return _connection!.InvokeAsync(
                "PlayCard",
                new PlayCardRequest
                {
                    CardInstanceId = cardInstanceId
                });
        }

        public Task AttackAsync(
            string attackerInstanceId,
            string targetMinionInstanceId = null)
        {
            return _connection!.InvokeAsync(
                "Attack",
                new AttackRequest
                {
                    AttackerInstanceId = attackerInstanceId,
                    TargetMinionInstanceId = targetMinionInstanceId
                });
        }

        public Task EndTurnAsync()
        {
            return _connection!.InvokeAsync("EndTurn");
        }

        public Task SurrenderAsync()
        {
            return _connection!.InvokeAsync("Surrender");
        }

        public async ValueTask DisposeAsync()
        {
            if (_connection == null)
            {
                return;
            }

            var connection = _connection;
            _connection = null;

            if (connection.State != HubConnectionState.Disconnected)
            {
                await connection.StopAsync();
            }

            await connection.DisposeAsync();
        }
    }
}
