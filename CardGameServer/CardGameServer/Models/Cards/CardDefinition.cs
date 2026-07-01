namespace CardGameServer.Models.Cards;

public sealed class CardDefinition
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;

    public CardType Type { get; init; }
    public CardRarity Rarity { get; init; }
    public CardEffectType EffectType { get; init; }

    public int Cost { get; init; }
    public int Attack { get; init; }
    public int Health { get; init; }
    public int EffectValue { get; init; }

    public string AddressableKey { get; init; } = string.Empty;
}