namespace CardGameServer.Game.Battle;

public sealed class BattleMinion
{
    public string InstanceId { get; init; } = Guid.NewGuid().ToString("N");

    public int CardId { get; init; }

    public int Attack { get; set; }

    public int Health { get; set; }

    public bool CanAttack { get; set; }
}