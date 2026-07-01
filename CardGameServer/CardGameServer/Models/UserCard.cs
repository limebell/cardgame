namespace CardGameServer.Models;

public class UserCard
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public int CardId { get; set; }
    public int Count { get; set; }
}