// CardData.cs
using UnityEngine;

public enum CardType{Attack,Defense,Heal}
public enum CardRarity{Common,Uncommon,Rare,Epic,Legendary}

public enum SpecialEffect
{
    None,               // Normal kartlar
    IgnoreShield,       // Eye Contact
    DamageReflection,   // Damage Reflection
    InfiniteShield1Turn,// Oblivion's Armor
    MultiplyDamageByHandCount, // Sharpen
    SkipEnemyTurn,      // Mute
    DOT3x10,            // Hemorrhage
    RageAttack,         // Shadow Rage
    LifeSteal,          // LifeSteal
    ChaosEffect,        // Chaos
    ReverseCardsEffect,  // Fabric of Reality
    WeakenNextTurnDamage// Weaken
}

[CreateAssetMenu(fileName = "NewCard", menuName = "Card/CardData")]
public class CardData : ScriptableObject
{
    public string cardName;
    public Sprite cardImage;
    public CardType cardType;
    public CardRarity rarity;
    public int amount;

    public int shieldDuration;
    public bool isOneRoundShield;

    public SpecialEffect specialEffect = SpecialEffect.None;
}

