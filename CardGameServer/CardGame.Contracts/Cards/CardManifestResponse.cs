namespace CardGame.Contracts.Cards
{
    public sealed class CardManifestResponse
    {
        public string Version { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public int CardCount { get; set; }
    }
}