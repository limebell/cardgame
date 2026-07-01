using CardGame.Contracts.Auth;
using CardGameServer.Models;
using CardGameServer.Options;
using CardGameServer.Services.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CardGameServer.Services.Auth;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    IJwtService jwtService,
    StarterCardService starterCardService,
    IOptions<JwtOptions> jwtOptions,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<UserResponse> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.UserName,
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            throw new Exception(result.Errors.First().Description);
        }

        await userManager.AddToRoleAsync(user, "User");

        await starterCardService.GrantStarterCardsAsync(user.Id);

        return new UserResponse
        {
            UserId = user.Id,
            UserName = user.UserName!,
            Currency = user.Currency
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await userManager.FindByNameAsync(request.UserName);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        var result = await userManager.CheckPasswordAsync(user, request.Password);
        if (!result)
        {
            throw new Exception("Invalid password");
        }

        return await GenerateTokensAsync(user);
    }

    public async Task<AuthResponse> RefreshTokensAsync(string refreshToken)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        logger.LogInformation("[Auth] Refreshing token {RefreshToken} for user {UserId}", refreshToken, user?.Id);
        if (user == null)
        {
            throw new Exception("Invalid refresh token");
        }

        if (user.RefreshTokenExpireAt < DateTime.UtcNow)
        {
            throw new Exception("Refresh token expired");
        }

        return await GenerateTokensAsync(user);
    }

    [Authorize]
    public async Task LogoutAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        user.RefreshToken = null;
        user.RefreshTokenExpireAt = null;
        await userManager.UpdateAsync(user);
    }
    
    private async Task<AuthResponse> GenerateTokensAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var accessToken = jwtService.GenerateAccessTokenAsync(user, roles);
        var newRefreshToken = jwtService.GenerateRefreshToken();
        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpireAt = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpireDays);
        await userManager.UpdateAsync(user);

        return new AuthResponse
        {
            UserId = user.Id,
            UserName = user.UserName!,
            AccessToken = accessToken,
            RefreshToken = newRefreshToken
        };
    }
}