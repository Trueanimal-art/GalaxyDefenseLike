using System;
using UnityEngine;

public enum UpgradeCardType
{
    PlayerDamage,
    PlayerFireRate,
    PlayerRange,
    BaseMaxHealth,
    BaseHeal,
    BuildTower,
    TowerDamage,
    TowerFireRate,
    TowerRange
}

public enum CardRarity
{
    Common,
    Uncommon,
    Rare,
    Epic
}

[Serializable]
public class CardDefinition
{
    [SerializeField] private string id;
    [SerializeField] private string title;
    [TextArea(2, 4)]
    [SerializeField] private string description;
    [SerializeField] private UpgradeCardType type;
    [SerializeField] private CardRarity rarity = CardRarity.Common;
    [Min(1)]
    [SerializeField] private int weight = 10;
    [SerializeField] private int intAmount;
    [SerializeField] private float floatAmount;
    [SerializeField] private TowerDefinition towerDefinition;

    public string Id => id;
    public string Title => title;
    public string Description => description;
    public UpgradeCardType Type => type;
    public CardRarity Rarity => rarity;
    public int Weight => weight;
    public int IntAmount => intAmount;
    public float FloatAmount => floatAmount;
    public TowerDefinition TowerDefinition => towerDefinition;

    public CardDefinition()
    {
    }

    public CardDefinition(
        string id,
        string title,
        string description,
        UpgradeCardType type,
        CardRarity rarity,
        int weight,
        int intAmount = 0,
        float floatAmount = 0f,
        TowerDefinition towerDefinition = null)
    {
        this.id = id;
        this.title = title;
        this.description = description;
        this.type = type;
        this.rarity = rarity;
        this.weight = Mathf.Max(1, weight);
        this.intAmount = intAmount;
        this.floatAmount = floatAmount;
        this.towerDefinition = towerDefinition;
    }

    public string GetButtonText()
    {
        string rarityText = rarity == CardRarity.Common ? string.Empty : $" [{rarity}]";
        return $"{title}{rarityText}\n{description}";
    }
}
