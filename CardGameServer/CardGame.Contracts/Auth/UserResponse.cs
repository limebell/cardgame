namespace CardGame.Contracts.Auth
{
    public sealed class UserResponse
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int Currency { get; set; }
    }
}