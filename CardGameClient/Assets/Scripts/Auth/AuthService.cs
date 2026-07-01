using System;
using System.Threading.Tasks;
using CardGame.Client.Network;

namespace CardGame.Client.Auth
{
    public sealed class AuthService
    {
        private readonly AuthApi _authApi;
        private readonly AuthSession _session;

        public AuthSession Session => _session;

        public AuthService(ApiClient apiClient)
        {
            _authApi = new AuthApi(apiClient);
            _session = new AuthSession();
        }

        public bool HasStoredSession => !string.IsNullOrEmpty(_session.RefreshToken);

        public async Task<bool> TryRestoreSessionAsync()
        {
            if (!HasStoredSession)
            {
                return false;
            }

            try
            {
                var response = await _authApi.RefreshAsync(_session.RefreshToken);
                _session.Set(response);
                _authApi.SetAccessToken(response.AccessToken);
                return true;
            }
            catch (Exception)
            {
                _session.Clear();
                _authApi.ClearAccessToken();
                return false;
            }
        }

        public async Task LoginAsync(string userName, string password)
        {
            var response = await _authApi.LoginAsync(userName, password);
            _session.Set(response);
            _authApi.SetAccessToken(response.AccessToken);
        }

        public async Task RegisterAsync(string userName, string password)
        {
            await _authApi.RegisterAsync(userName, password);
        }

        public void Logout()
        {
            _session.Clear();
            _authApi.ClearAccessToken();
        }
    }
}
