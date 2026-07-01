using System.Collections.Generic;

namespace CardGame.Contracts.Battle
{
    public sealed class OpponentBattleStateResponse
    {
        public string UserName { get; set; } = string.Empty;

        public int Hp { get; set; }
        public int Mana { get; set; }
        public int MaxMana { get; set; }
        public int DeckCount { get; set; }
        public int HandCount { get; set; }
        public List<BoardMinionResponse> Board { get; set; } = new List<BoardMinionResponse>();
    }
}