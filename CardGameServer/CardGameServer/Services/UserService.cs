using CardGame.Contracts.Auth;
using CardGameServer.Models;
using Microsoft.AspNetCore.Identity;

namespace CardGameServer.Services.Cards;
public sealed class UserService(UserManager<ApplicationUser> userManager)
{
    public async Task<UserResponse> GetUserAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        return new UserResponse
        {
            UserId = user.Id,
            UserName = user.UserName!,
            Currency = user.Currency
        };
    }

    public async Task AddCurrencyAsync(string userId, int amount)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        user.Currency += amount;
        await userManager.UpdateAsync(user);
    }
}