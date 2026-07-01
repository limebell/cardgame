namespace CardGameServer.Game.Battle;

public sealed class BattlePlayerState
{
    public string UserId { get; init; } = null!;

    public string UserName { get; init; } = null!;

    public int Hp { get; set; } = BattleConstants.StartingHp;

    public int Mana { get; set; }

    public int MaxMana { get; set; }

    public List<BattleCard> Deck { get; } = [];
    public List<BattleCard> Hand { get; } = [];
    public List<BattleMinion> Board { get; } = [];

    public bool HasEndedTurn { get; set; }
}