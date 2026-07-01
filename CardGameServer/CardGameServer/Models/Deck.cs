namespace CardGameServer.Models;

public class Deck
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public List<DeckCard> Cards { get; set; } = new();
}