using CardGame.Contracts.Battle;
using CardGameServer.Data;
using CardGameServer.Game.Battle;
using CardGameServer.Models;

namespace CardGameServer.Services.Game;

public sealed class BattleResultService(AppDbContext dbContext)
{
    public async Task SaveResultAsync(BattleSession session)
    {
        if (session.Status != BattleStatus.Finished)
            return;

        var alreadySaved = dbContext.BattleResults
            .Any(x => x.BattleId == session.BattleId);

        if (alreadySaved)
            return;

        dbContext.BattleResults.Add(new BattleResult
        {
            BattleId = session.BattleId,
            PlayerAUserId = session.PlayerA.UserId,
            PlayerBUserId = session.PlayerB.UserId,
            WinnerUserId = session.WinnerUserId,
            TotalTurn = session.Turn
        });

        await dbContext.SaveChangesAsync();
    }
}