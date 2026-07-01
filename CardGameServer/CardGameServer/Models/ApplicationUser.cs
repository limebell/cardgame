using Microsoft.AspNetCore.Identity;

namespace CardGameServer.Models;

public class ApplicationUser : IdentityUser
{
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpireAt { get; set; }
    public int Currency { get; set; } = 0;
}