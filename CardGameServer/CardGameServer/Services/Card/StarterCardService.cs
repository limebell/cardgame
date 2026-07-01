using CardGameServer.Data;
using CardGameServer.Models;

public sealed class StarterCardService(AppDbContext dbContext)
{
    public async Task GrantStarterCardsAsync(string userId)
    {
        var starterCards = new[]
        {
            new UserCard { UserId = userId, CardId = 1, Count = 2 },
            new UserCard { UserId = userId, CardId = 2, Count = 2 },
            new UserCard { UserId = userId, CardId = 3, Count = 2 },
            new UserCard { UserId = userId, CardId = 4, Count = 2 },
            new UserCard { UserId = userId, CardId = 5, Count = 2 }
        };

        dbContext.UserCards.AddRange(starterCards);

        await dbContext.SaveChangesAsync();
    }
}