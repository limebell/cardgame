using CardGame.Contracts.Auth;

namespace CardGameServer.Services.Auth;

public interface IAuthService
{
    Task<UserResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshTokensAsync(string refreshToken);
    Task LogoutAsync(string userId);
}