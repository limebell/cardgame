namespace CardGameServer.Models.Cards;

public enum CardEffectType
{
    None = 0,
    DamageEnemy = 1,
    DamageEnemyMinion = 2,
    DrawCard = 3,
    Heal = 4,
}