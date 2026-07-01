namespace CardGame.Contracts.Battle
{
    public sealed class HandCardResponse
    {
        public string InstanceId { get; set; } = null!;
        public int CardId { get; set; }
        public int Cost { get; set; }
        public int Attack { get; set; }
        public int Health { get; set; }
    }
}