using System.Collections.Generic;

namespace CardGame.Contracts.Battle
{
    public sealed class PlayerBattleStateResponse
    {
        public int Hp { get; set; }

        public int Mana { get; set; }

        public int MaxMana { get; set; }

        public int DeckCount { get; set; }

        public List<HandCardResponse> Hand { get; set; } = new List<HandCardResponse>();

        public List<BoardMinionResponse> Board { get; set; } = new List<BoardMinionResponse>();
    }
}