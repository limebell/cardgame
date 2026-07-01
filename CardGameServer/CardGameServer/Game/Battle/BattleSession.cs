using CardGame.Contracts.Battle;
namespace CardGameServer.Game.Battle;

public sealed class BattleSession
{
    public string BattleId { get; } = Guid.NewGuid().ToString("N");

    public BattlePlayerState PlayerA { get; init; } = null!;
    public BattlePlayerState PlayerB { get; init; } = null!;

    public string CurrentTurnUserId { get; set; } = null!;

    public int Turn { get; set; } = 1;

    public BattleStatus Status { get; set; } = BattleStatus.InProgress;

    public string? WinnerUserId { get; set; }

    public string? PlayerAConnectionId { get; set; }
    public string? PlayerBConnectionId { get; set; }

    public BattlePlayerState GetPlayer(string userId)
    {
        if (PlayerA.UserId == userId)
            return PlayerA;

        if (PlayerB.UserId == userId)
            return PlayerB;

        throw new InvalidOperationException("User is not in this battle.");
    }

    public BattlePlayerState GetOpponent(string userId)
    {
        if (PlayerA.UserId == userId)
            return PlayerB;

        if (PlayerB.UserId == userId)
            return PlayerA;

        throw new InvalidOperationException("User is not in this battle.");
    }

    public bool ContainsUser(string userId)
    {
        return PlayerA.UserId == userId || PlayerB.UserId == userId;
    }
}