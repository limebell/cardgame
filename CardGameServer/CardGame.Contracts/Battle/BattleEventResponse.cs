namespace CardGame.Contracts.Battle
{
    public sealed class BattleEventResponse
    {
        public BattleEventType Type { get; set; }

        public string ActorUserId { get; set; } = null!;

        public string? SourceInstanceId { get; set; }

        public string? TargetInstanceId { get; set; }

        public int? SourceCardId { get; set; }

        public int? Damage { get; set; }

        public string? WinnerUserId { get; set; }
    }
}