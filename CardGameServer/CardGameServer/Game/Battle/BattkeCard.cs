namespace CardGameServer.Game.Battle;

public sealed class BattleCard
{
    public string InstanceId { get; init; } = Guid.NewGuid().ToString("N");

    public int CardId { get; init; }

    public int Cost { get; init; }

    public int Attack { get; init; }

    public int Health { get; init; }
}