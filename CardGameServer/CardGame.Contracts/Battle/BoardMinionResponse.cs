namespace CardGame.Contracts.Battle
{
    public sealed class BoardMinionResponse
    {
        public string InstanceId { get; set; } = null!;
        public int CardId { get; set; }
        public int Attack { get; set; }
        public int Health { get; set; }
        public bool CanAttack { get; set; }
    }
}