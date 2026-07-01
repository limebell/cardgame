using CardGameServer.Game.Battle;
using CardGame.Contracts.Battle;

namespace CardGameServer.Services.Game;

public sealed class BattleActionResult
{
    public BattleSession Session { get; init; } = null!;

    public List<BattleEventResponse> Events { get; init; } = [];
}