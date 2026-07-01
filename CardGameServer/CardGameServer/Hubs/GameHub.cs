using System.Security.Claims;
using CardGame.Contracts.Battle;
using CardGameServer.Game.Battle;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using CardGameServer.Services.Cards;
using CardGameServer.Services.Game;

namespace CardGameServer.Hubs;

[Authorize]
public sealed class GameHub(
    MatchmakingService matchmaking,
    BattleSessionManager battleSessions,
    BattleService battleService,
    BattleResultService battleResultService,
    UserService userService,
    ILogger<GameHub> logger) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = GetUserId();

        var session = battleSessions.GetByUserId(userId);

        if (session != null)
        {
            AttachConnection(session, userId, Context.ConnectionId);

            await Groups.AddToGroupAsync(Context.ConnectionId, session.BattleId);

            await Clients.Caller.SendAsync(
                "BattleState",
                ToResponse(session, userId));
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetUserId();

        matchmaking.Remove(userId);

        var session = battleSessions.GetByUserId(userId);

        if (session != null && session.Status == BattleStatus.InProgress)
        {
            await Clients
                .Group(session.BattleId)
                .SendAsync("PlayerDisconnected", userId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task FindMatch()
    {
        var userId = GetUserId();

        logger.LogInformation("[GameHub] User {UserId} is finding a match", userId);

        var existingSession = battleSessions.GetByUserId(userId);

        if (existingSession != null &&
            existingSession.Status == BattleStatus.InProgress)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, existingSession.BattleId);

            await Clients.Caller.SendAsync(
                "BattleState",
                ToResponse(existingSession, userId));

            return;
        }

        logger.LogInformation("[GameHub] User {UserId} is not in a battle", userId);
        await Clients.Caller.SendAsync("MatchmakingStarted");

        var match = matchmaking.Enqueue(userId);

        if (match == null)
        {
            return;
        }

        // TODO: Restrict total concurrent game sessions. If session limit is reached, do not resolve matchmaking.
        logger.LogInformation("[GameHub] User {UserId} is creating a battle", userId);

        var playerA = await userService.GetUserAsync(match.Value.PlayerA);
        var playerB = await userService.GetUserAsync(match.Value.PlayerB);

        var session = battleSessions.CreateBattle(
            match.Value.PlayerA,
            match.Value.PlayerB,
            playerA.UserName,
            playerB.UserName);

        await Clients.User(match.Value.PlayerA)
            .SendAsync("MatchFound", session.BattleId);

        await Clients.User(match.Value.PlayerB)
            .SendAsync("MatchFound", session.BattleId);

        await SendBattleStateToPlayers(session);
    }

    public Task CancelMatchmaking()
    {
        var userId = GetUserId();

        logger.LogInformation("[GameHub] User {UserId} is canceling matchmaking", userId);

        matchmaking.Remove(userId);

        return Clients.Caller.SendAsync("MatchmakingCanceled");
    }

    public async Task JoinBattle(string battleId)
    {
        var userId = GetUserId();

        logger.LogInformation("[GameHub] User {UserId} is joining battle {BattleId}", userId, battleId);

        var session = battleSessions.GetByBattleId(battleId)
            ?? throw new HubException("Battle not found.");

        if (session.PlayerA.UserId != userId &&
            session.PlayerB.UserId != userId)
        {
            throw new HubException("You are not a participant of this battle.");
        }

        AttachConnection(session, userId, Context.ConnectionId);

        await Groups.AddToGroupAsync(Context.ConnectionId, session.BattleId);

        await Clients.Caller.SendAsync(
            "BattleState",
            ToResponse(session, userId));
    }
    

    public async Task PlayCard(PlayCardRequest request)
    {
        var result = battleService.PlayCard(GetUserId(), request);

        await SendBattleResultAsync(result);    
    }

    public async Task Attack(AttackRequest request)
    {
        var result = battleService.Attack(GetUserId(), request);

        await SendBattleResultAsync(result);
    }

    public async Task EndTurn()
    {
        var result = battleService.EndTurn(GetUserId());

        await SendBattleResultAsync(result);
    }

    public async Task Surrender()
    {
        var result = battleService.Surrender(GetUserId());

        await SendBattleResultAsync(result);
    }

    private async Task SendBattleResultAsync(BattleActionResult result)
    {
        await SendBattleEvents(result);
        await SendBattleStateToPlayers(result.Session);

        if (result.Session.Status == BattleStatus.Finished)
        {
            await battleResultService.SaveResultAsync(result.Session);
            battleSessions.RemoveBattle(result.Session.BattleId);
        }
    }

    private async Task SendBattleEvents(BattleActionResult result)
    {
        foreach (var battleEvent in result.Events)
        {
            await Clients
                .Group(result.Session.BattleId)
                .SendAsync("BattleEvent", battleEvent);
        }
    }

    private async Task SendBattleStateToPlayers(BattleSession session)
    {
        await Clients.User(session.PlayerA.UserId)
            .SendAsync("BattleState", ToResponse(session, session.PlayerA.UserId));

        await Clients.User(session.PlayerB.UserId)
            .SendAsync("BattleState", ToResponse(session, session.PlayerB.UserId));
    }

    private static int GetCardDamage(int cardId)
    {
        return cardId switch
        {
            1 => 3,
            2 => 5,
            3 => 8,
            _ => 1
        };
    }

    private static BattleStateResponse ToResponse(
        BattleSession session,
        string viewerUserId)
    {
        var you = session.GetPlayer(viewerUserId);
        var opponent = session.GetOpponent(viewerUserId);

        return new BattleStateResponse
        {
            BattleId = session.BattleId,
            Turn = session.Turn,
            IsMyTurn = session.CurrentTurnUserId == viewerUserId,
            Status = session.Status,
            WinnerUserId = session.WinnerUserId,

            You = new PlayerBattleStateResponse
            {
                Hp = you.Hp,
                Mana = you.Mana,
                MaxMana = you.MaxMana,
                DeckCount = you.Deck.Count,
                Hand = you.Hand.Select(x => new HandCardResponse
                {
                    InstanceId = x.InstanceId,
                    CardId = x.CardId,
                    Cost = x.Cost,
                    Attack = x.Attack,
                    Health = x.Health
                }).ToList(),
                Board = you.Board.Select(ToBoardMinionResponse).ToList()
            },

            Opponent = new OpponentBattleStateResponse
            {
                UserName = opponent.UserName,
                Hp = opponent.Hp,
                Mana = opponent.Mana,
                MaxMana = opponent.MaxMana,
                DeckCount = opponent.Deck.Count,
                HandCount = opponent.Hand.Count,
                Board = opponent.Board.Select(ToBoardMinionResponse).ToList()
            }
        };
    }

    private static BoardMinionResponse ToBoardMinionResponse(BattleMinion minion)
    {
        return new BoardMinionResponse
        {
            InstanceId = minion.InstanceId,
            CardId = minion.CardId,
            Attack = minion.Attack,
            Health = minion.Health,
            CanAttack = minion.CanAttack
        };
    }

    private static void AttachConnection(
        BattleSession session,
        string userId,
        string connectionId)
    {
        if (userId == session.PlayerA.UserId)
            session.PlayerAConnectionId = connectionId;
        else if (userId == session.PlayerB.UserId)
            session.PlayerBConnectionId = connectionId;
    }

    private string GetUserId()
    {
        return Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new HubException("Unauthorized.");
    }
}