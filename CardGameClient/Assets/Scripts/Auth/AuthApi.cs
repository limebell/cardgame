using System.Threading.Tasks;
using CardGame.Client.Network;
using CardGame.Contracts.Auth;

namespace CardGame.Client.Auth
{
    public sealed class AuthApi
    {
        public readonly ApiClient _apiClient;

        public AuthApi(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<AuthResponse> LoginAsync(string userName, string password)
        {
            return await _apiClient.PostJsonAsync<LoginRequest, AuthResponse>(
                "/api/auth/login",
                new LoginRequest { UserName = userName, Password = password }
            );
        }

        public async Task RegisterAsync(string userName, string password)
        {
            await _apiClient.PostJsonAsync<RegisterRequest>(
                "/api/auth/register",
                new RegisterRequest { UserName = userName, Password = password }
            );
        }

        public async Task<AuthResponse> RefreshAsync(string refreshToken)
        {
            return await _apiClient.PostJsonAsync<RefreshRequest, AuthResponse>(
                "/api/auth/refresh",
                new RefreshRequest { RefreshToken = refreshToken }
            );
        }

        public void SetAccessToken(string accessToken)
        {
            _apiClient.SetAccessToken(accessToken);
        }

        public void ClearAccessToken()
        {
            _apiClient.ClearAccessToken();
        }
    }
}