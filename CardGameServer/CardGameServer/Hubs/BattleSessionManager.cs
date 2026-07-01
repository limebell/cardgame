using System.Collections.Concurrent;
using CardGameServer.Game.Battle;

namespace CardGameServer.Hubs;

public sealed class BattleSessionManager
{
    private readonly ConcurrentDictionary<string, BattleSession> _sessions = new();
    private readonly ConcurrentDictionary<string, string> _userBattleMap = new();

    public BattleSession CreateBattle(
        string playerAUserId,
        string playerBUserId,
        string playerAUserName,
        string playerBUserName)
    {
        var playerA = new BattlePlayerState
        {
            UserId = playerAUserId,
            UserName = playerAUserName
        };

        var playerB = new BattlePlayerState
        {
            UserId = playerBUserId,
            UserName = playerBUserName
        };

        CreateTemporaryDeck(playerA);
        CreateTemporaryDeck(playerB);

        DrawStartingHand(playerA);
        DrawStartingHand(playerB);

        var session = new BattleSession
        {
            PlayerA = playerA,
            PlayerB = playerB,
            CurrentTurnUserId = playerA.UserId
        };

        StartFirstTurn(playerA);

        _sessions[session.BattleId] = session;
        _userBattleMap[playerAUserId] = session.BattleId;
        _userBattleMap[playerBUserId] = session.BattleId;

        return session;
    }

    public BattleSession? GetByBattleId(string battleId)
    {
        _sessions.TryGetValue(battleId, out var session);
        return session;
    }

    public BattleSession? GetByUserId(string userId)
    {
        if (!_userBattleMap.TryGetValue(userId, out var battleId))
            return null;

        return GetByBattleId(battleId);
    }

    public void RemoveBattle(string battleId)
    {
        if (!_sessions.TryRemove(battleId, out var session))
            return;

        _userBattleMap.TryRemove(session.PlayerA.UserId, out _);
        _userBattleMap.TryRemove(session.PlayerB.UserId, out _);
    }

    private static void CreateTemporaryDeck(BattlePlayerState player)
    {
        for (var i = 0; i < 10; i++)
        {
            player.Deck.Add(new BattleCard
            {
                CardId = 1,
                Cost = 1,
                Attack = 1,
                Health = 2
            });

            player.Deck.Add(new BattleCard
            {
                CardId = 2,
                Cost = 2,
                Attack = 2,
                Health = 3
            });

            player.Deck.Add(new BattleCard
            {
                CardId = 3,
                Cost = 3,
                Attack = 3,
                Health = 4
            });
        }

        Shuffle(player.Deck);
    }

    private static void DrawStartingHand(BattlePlayerState player)
    {
        for (var i = 0; i < BattleConstants.StartingHandCount; i++)
        {
            DrawCard(player);
        }
    }

    private static void StartFirstTurn(BattlePlayerState player)
    {
        player.MaxMana = 1;
        player.Mana = 1;
    }

    private static void DrawCard(BattlePlayerState player)
    {
        if (player.Deck.Count == 0)
        {
            player.Hp -= 1;
            return;
        }

        var card = player.Deck[0];

        player.Deck.RemoveAt(0);
        player.Hand.Add(card);
    }

    private static void Shuffle<T>(IList<T> list)
    {
        var random = Random.Shared;

        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);

            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}