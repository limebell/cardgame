namespace CardGame.Contracts.Battle
{
    public sealed class BattleStateResponse
    {
        public string BattleId { get; set; } = null!;

        public int Turn { get; set; }

        public bool IsMyTurn { get; set; }

        public BattleStatus Status { get; set; }

        public string? WinnerUserId { get; set; }

        public PlayerBattleStateResponse You { get; set; } = null!;

        public OpponentBattleStateResponse Opponent { get; set; } = null!;
    }
}