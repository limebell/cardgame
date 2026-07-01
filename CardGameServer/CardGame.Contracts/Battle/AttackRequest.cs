namespace CardGame.Contracts.Battle
{
    public sealed class AttackRequest
    {
        public string AttackerInstanceId { get; set; } = null!;

        public string? TargetMinionInstanceId { get; set; }
    }
}