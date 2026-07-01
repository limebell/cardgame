namespace CardGameServer.Models;

public class DeckCard
{
    public int Id { get; set; }

    public int DeckId { get; set; }
    public Deck Deck { get; set; } = null!;

    public int CardId { get; set; }
    public int Count { get; set; }
}