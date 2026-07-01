using CardGameServer.Game.Battle;
using CardGame.Contracts.Battle;
using Microsoft.AspNetCore.SignalR;
using CardGameServer.Hubs;

namespace CardGameServer.Services.Game;

public sealed class BattleService(BattleSessionManager battleSessions)
{
    public BattleActionResult PlayCard(string userId, PlayCardRequest request)
    {
        var session = GetSession(userId);
        var events = new List<BattleEventResponse>();

        lock (session)
        {
            ValidateInProgress(session);
            ValidateTurn(session, userId);

            var player = session.GetPlayer(userId);

            var card = player.Hand.FirstOrDefault(x =>
                x.InstanceId == request.CardInstanceId);

            if (card == null)
                throw new HubException("Card not found in hand.");

            if (player.Mana < card.Cost)
                throw new HubException("Not enough mana.");

            if (player.Board.Count >= BattleConstants.MaxBoardSize)
                throw new HubException("Board is full.");

            player.Hand.Remove(card);
            player.Mana -= card.Cost;

            player.Board.Add(new BattleMinion
            {
                InstanceId = card.InstanceId,
                CardId = card.CardId,
                Attack = card.Attack,
                Health = card.Health,
                CanAttack = false
            });

            events.Add(new BattleEventResponse
            {
                Type = BattleEventType.CardPlayed,
                ActorUserId = userId,
                SourceInstanceId = card.InstanceId,
                SourceCardId = card.CardId
            });
        }

        return new BattleActionResult
        {
            Session = session,
            Events = events
        };
    }

    public BattleActionResult Attack(string userId, AttackRequest request)
    {
        var session = GetSession(userId);
        var events = new List<BattleEventResponse>();

        lock (session)
        {
            ValidateInProgress(session);
            ValidateTurn(session, userId);

            var player = session.GetPlayer(userId);
            var opponent = session.GetOpponent(userId);

            var attacker = player.Board.FirstOrDefault(x =>
                x.InstanceId == request.AttackerInstanceId);

            if (attacker == null)
                throw new HubException("Attacker not found.");

            if (!attacker.CanAttack)
                throw new HubException("This minion cannot attack.");

            if (request.TargetMinionInstanceId == null)
            {
                opponent.Hp -= attacker.Attack;
                attacker.CanAttack = false;

                events.Add(new BattleEventResponse
                {
                    Type = BattleEventType.HeroAttacked,
                    ActorUserId = userId,
                    SourceInstanceId = attacker.InstanceId,
                    Damage = attacker.Attack
                });
            }
            else
            {
                var target = opponent.Board.FirstOrDefault(x =>
                    x.InstanceId == request.TargetMinionInstanceId);

                if (target == null)
                    throw new HubException("Target not found.");

                target.Health -= attacker.Attack;
                attacker.Health -= target.Attack;
                attacker.CanAttack = false;

                events.Add(new BattleEventResponse
                {
                    Type = BattleEventType.MinionAttacked,
                    ActorUserId = userId,
                    SourceInstanceId = attacker.InstanceId,
                    TargetInstanceId = target.InstanceId,
                    Damage = attacker.Attack
                });

                AddDeathEvents(events, userId, attacker, target);

                RemoveDeadMinions(player);
                RemoveDeadMinions(opponent);
            }

            CheckBattleFinished(session, events, userId);
        }

        return new BattleActionResult
        {
            Session = session,
            Events = events
        };
    }

    public BattleActionResult EndTurn(string userId)
    {
        var session = GetSession(userId);
        var events = new List<BattleEventResponse>();

        lock (session)
        {
            ValidateInProgress(session);
            ValidateTurn(session, userId);

            var nextPlayer = session.GetOpponent(userId);

            session.CurrentTurnUserId = nextPlayer.UserId;
            session.Turn++;

            StartTurn(nextPlayer);

            events.Add(new BattleEventResponse
            {
                Type = BattleEventType.TurnEnded,
                ActorUserId = userId
            });

            CheckBattleFinished(session, events, userId);
        }

        return new BattleActionResult
        {
            Session = session,
            Events = events
        };
    }

    public BattleActionResult Surrender(string userId)
    {
        var session = GetSession(userId);
        var events = new List<BattleEventResponse>();

        lock (session)
        {
            if (session.Status == BattleStatus.Finished)
            {
                return new BattleActionResult
                {
                    Session = session,
                    Events = events
                };
            }

            var opponent = session.GetOpponent(userId);

            session.Status = BattleStatus.Finished;
            session.WinnerUserId = opponent.UserId;

            events.Add(new BattleEventResponse
            {
                Type = BattleEventType.BattleFinished,
                ActorUserId = userId,
                WinnerUserId = session.WinnerUserId
            });
        }

        return new BattleActionResult
        {
            Session = session,
            Events = events
        };
    }

    private BattleSession GetSession(string userId)
    {
        return battleSessions.GetByUserId(userId)
            ?? throw new HubException("Battle not found.");
    }

    private static void ValidateInProgress(BattleSession session)
    {
        if (session.Status != BattleStatus.InProgress)
            throw new HubException("Battle is not in progress.");
    }

    private static void ValidateTurn(BattleSession session, string userId)
    {
        if (session.CurrentTurnUserId != userId)
            throw new HubException("It is not your turn.");
    }

    private static void StartTurn(BattlePlayerState player)
    {
        if (player.MaxMana < BattleConstants.MaxMana)
            player.MaxMana++;

        player.Mana = player.MaxMana;

        foreach (var minion in player.Board)
            minion.CanAttack = true;

        DrawCard(player);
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

    private static void RemoveDeadMinions(BattlePlayerState player)
    {
        player.Board.RemoveAll(x => x.Health <= 0);
    }

    private static void AddDeathEvents(
        List<BattleEventResponse> events,
        string actorUserId,
        BattleMinion attacker,
        BattleMinion target)
    {
        if (target.Health <= 0)
        {
            events.Add(new BattleEventResponse
            {
                Type = BattleEventType.MinionDied,
                ActorUserId = actorUserId,
                TargetInstanceId = target.InstanceId
            });
        }

        if (attacker.Health <= 0)
        {
            events.Add(new BattleEventResponse
            {
                Type = BattleEventType.MinionDied,
                ActorUserId = actorUserId,
                TargetInstanceId = attacker.InstanceId
            });
        }
    }

    private static void CheckBattleFinished(
        BattleSession session,
        List<BattleEventResponse> events,
        string actorUserId)
    {
        if (session.PlayerA.Hp <= 0 && session.PlayerB.Hp <= 0)
        {
            session.Status = BattleStatus.Finished;
            session.WinnerUserId = null;
        }
        else if (session.PlayerA.Hp <= 0)
        {
            session.Status = BattleStatus.Finished;
            session.WinnerUserId = session.PlayerB.UserId;
        }
        else if (session.PlayerB.Hp <= 0)
        {
            session.Status = BattleStatus.Finished;
            session.WinnerUserId = session.PlayerA.UserId;
        }
        else
        {
            return;
        }

        events.Add(new BattleEventResponse
        {
            Type = BattleEventType.BattleFinished,
            ActorUserId = actorUserId,
            WinnerUserId = session.WinnerUserId
        });
    }
}