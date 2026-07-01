using CardGameServer.Models;

namespace CardGameServer.Services.Jwt;

public interface IJwtService
{
    string GenerateAccessTokenAsync(ApplicationUser user, IList<string> roles);
    string GenerateRefreshToken();
}