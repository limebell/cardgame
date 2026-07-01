using System;

namespace CardGame.Client.Cards
{
    [Serializable]
    public class CardData
    {
        public int id;
        public string name;
        public string type;
        public string rarity;
        public string effectType;
        public int cost;
        public int attack;
        public int health;
        public int effectValue;
        public string addressableKey;
    }
}