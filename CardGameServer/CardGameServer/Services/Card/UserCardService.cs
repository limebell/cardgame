using CardGameServer.Data;
using CardGame.Contracts.Cards;
using Microsoft.EntityFrameworkCore;

namespace CardGameServer.Services.Cards;

public sealed class UserCardService(AppDbContext dbContext)
{
    public async Task<List<UserCardResponse>> GetMyCardsAsync(string userId)
    {
        return await dbContext.UserCards
            .Where(x => x.UserId == userId)
            .Select(x => new UserCardResponse
            {
                CardId = x.CardId,
                Count = x.Count
            })
            .ToListAsync();
    }
}