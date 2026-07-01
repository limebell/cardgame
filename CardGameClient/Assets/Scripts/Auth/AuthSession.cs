using CardGame.Contracts.Auth;

namespace CardGame.Client.Auth
{
    public sealed class AuthSession
    {
        public string UserName => TokenStorage.GetUserName();
        public string UserId => TokenStorage.GetUserId();
        public string AccessToken { get; private set; } = string.Empty;
        public string RefreshToken => TokenStorage.GetRefreshToken();

        public bool IsLoggedIn => !string.IsNullOrEmpty(AccessToken);

        public void Set(AuthResponse authResponse)
        {
            AccessToken = authResponse.AccessToken;
            TokenStorage.SaveUserName(authResponse.UserName);
            TokenStorage.SaveUserId(authResponse.UserId);
            TokenStorage.SaveRefreshToken(authResponse.RefreshToken);
        }

        public void Clear()
        {
            AccessToken = string.Empty;
            TokenStorage.Clear();
        }
    }
}