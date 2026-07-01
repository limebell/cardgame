using System.Security.Claims;
using CardGame.Contracts.Auth;
using CardGameServer.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CardGameServer.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService, ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        try
        {
            logger.LogInformation("[Auth] Registering user {UserName}", request.UserName);
            var userResponse = await authService.RegisterAsync(request);
            logger.LogInformation("[Auth] User {UserName} registered successfully", request.UserName);
            return Ok(userResponse);
        }
        catch (Exception ex)
        {
            logger.LogError("[Auth] Error registering user {UserName}: {ErrorMessage}", request.UserName, ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        try
        {
            logger.LogInformation("[Auth] Logging in user {UserName}", request.UserName);
            var authResponse = await authService.LoginAsync(request);
            logger.LogInformation("[Auth] User {UserName} logged in successfully", request.UserName);

            return Ok(authResponse);
        }
        catch (Exception ex)
        {
            logger.LogError("[Auth] Error logging in user {UserName}: {ErrorMessage}", request.UserName, ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshTokens(RefreshRequest request)
    {
        var token = request.RefreshToken;
        try
        {
            logger.LogInformation("[Auth] Refreshing token {RefreshToken}", token);
            var authResponse = await authService.RefreshTokensAsync(token);
            logger.LogInformation("[Auth] Token refreshed successfully {RefreshToken}", token);
            return Ok(authResponse);
        }
        catch (Exception ex)
        {
            logger.LogError("[Auth] Error refreshing token {RefreshToken}: {ErrorMessage}", token, ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
        {
            return Unauthorized();
        }

        try
        {
            logger.LogInformation("[Auth] Logging out user {UserId}", userId);
            await authService.LogoutAsync(userId);
            logger.LogInformation("[Auth] User {UserId} logged out successfully", userId);
            return Ok();
        }
        catch (Exception ex)
        {
            logger.LogError("[Auth] Error logging out user {UserId}: {ErrorMessage}", userId, ex.Message);
            return BadRequest(ex.Message);
        }
    }
}