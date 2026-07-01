namespace CardGameServer.Models;

public sealed class BattleResult
{
    public int Id { get; set; }

    public string BattleId { get; set; } = null!;

    public string PlayerAUserId { get; set; } = null!;
    public string PlayerBUserId { get; set; } = null!;

    public string? WinnerUserId { get; set; }

    public int TotalTurn { get; set; }

    public DateTime FinishedAt { get; set; } = DateTime.UtcNow;
}