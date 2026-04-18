using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [Header("Card Pool")]
    [SerializeField] private bool useGeneratedDefaultCards = true;
    [SerializeField] private List<CardDefinition> customCards = new List<CardDefinition>();

    [Header("Offer Tuning")]
    [Min(1)]
    [SerializeField] private int buildTowerWeightMultiplier = 18;

    private readonly List<CardDefinition> cardPool = new List<CardDefinition>();

    public IReadOnlyList<CardDefinition> CardPool => cardPool;

    public void Initialize()
    {
        cardPool.Clear();

        if (customCards != null)
        {
            foreach (CardDefinition card in customCards)
            {
                if (card != null)
                {
                    cardPool.Add(card);
                }
            }
        }

        if (useGeneratedDefaultCards || cardPool.Count == 0)
        {
            BuildDefaultCards();
        }
    }

    public List<CardDefinition> DrawOptions(int count, Func<CardDefinition, bool> availabilityFilter)
    {
        List<CardDefinition> availableCards = cardPool
            .Where(card => card != null && (availabilityFilter == null || availabilityFilter(card)))
            .ToList();

        List<CardDefinition> result = new List<CardDefinition>();

        for (int i = 0; i < count && availableCards.Count > 0; i++)
        {
            CardDefinition selected = DrawWeightedCard(availableCards);
            result.Add(selected);
            availableCards.Remove(selected);
        }

        return result;
    }

    private CardDefinition DrawWeightedCard(List<CardDefinition> cards)
    {
        int totalWeight = 0;

        foreach (CardDefinition card in cards)
        {
            totalWeight += GetEffectiveWeight(card);
        }

        int roll = UnityEngine.Random.Range(0, totalWeight);

        foreach (CardDefinition card in cards)
        {
            roll -= GetEffectiveWeight(card);

            if (roll < 0)
            {
                return card;
            }
        }

        return cards[cards.Count - 1];
    }

    private int GetEffectiveWeight(CardDefinition card)
    {
        int weight = Mathf.Max(1, card.Weight);

        if (card.Type == UpgradeCardType.BuildTower)
        {
            weight *= Mathf.Max(1, buildTowerWeightMultiplier);
        }

        return weight;
    }

    private void BuildDefaultCards()
    {
        AddPlayerDamageCards();
        AddPlayerFireRateCards();
        AddPlayerRangeCards();
        AddBaseCards();
        AddTowerBuildCards();
        AddTowerUpgradeCards();
    }

    private void AddPlayerDamageCards()
    {
        AddCard("player_damage_1", "Sharpened Shot", "+2 player damage", UpgradeCardType.PlayerDamage, CardRarity.Common, 14, intAmount: 2);
        AddCard("player_damage_2", "Heavy Round", "+4 player damage", UpgradeCardType.PlayerDamage, CardRarity.Uncommon, 8, intAmount: 4);
        AddCard("player_damage_3", "Starbreaker Round", "+7 player damage", UpgradeCardType.PlayerDamage, CardRarity.Rare, 4, intAmount: 7);
        AddCard("player_damage_4", "Core Piercer", "+10 player damage", UpgradeCardType.PlayerDamage, CardRarity.Epic, 2, intAmount: 10);
        AddCard("player_damage_5", "Clean Barrel", "+1 player damage", UpgradeCardType.PlayerDamage, CardRarity.Common, 16, intAmount: 1);
        AddCard("player_damage_6", "Charged Tip", "+3 player damage", UpgradeCardType.PlayerDamage, CardRarity.Common, 12, intAmount: 3);
        AddCard("player_damage_7", "Meteor Slug", "+6 player damage", UpgradeCardType.PlayerDamage, CardRarity.Uncommon, 5, intAmount: 6);
    }

    private void AddPlayerFireRateCards()
    {
        AddCard("player_fire_rate_1", "Quicker Hands", "-0.05s player fire delay", UpgradeCardType.PlayerFireRate, CardRarity.Common, 14, floatAmount: 0.05f);
        AddCard("player_fire_rate_2", "Hot Chamber", "-0.08s player fire delay", UpgradeCardType.PlayerFireRate, CardRarity.Uncommon, 8, floatAmount: 0.08f);
        AddCard("player_fire_rate_3", "Pulse Loader", "-0.12s player fire delay", UpgradeCardType.PlayerFireRate, CardRarity.Rare, 4, floatAmount: 0.12f);
        AddCard("player_fire_rate_4", "Steady Rhythm", "-0.03s player fire delay", UpgradeCardType.PlayerFireRate, CardRarity.Common, 16, floatAmount: 0.03f);
        AddCard("player_fire_rate_5", "Snap Loader", "-0.06s player fire delay", UpgradeCardType.PlayerFireRate, CardRarity.Common, 10, floatAmount: 0.06f);
    }

    private void AddPlayerRangeCards()
    {
        AddCard("player_range_1", "Long Sight", "+1.0 player range", UpgradeCardType.PlayerRange, CardRarity.Common, 10, floatAmount: 1f);
        AddCard("player_range_2", "Wide Scanner", "+1.8 player range", UpgradeCardType.PlayerRange, CardRarity.Uncommon, 6, floatAmount: 1.8f);
        AddCard("player_range_3", "Deep Lock", "+3.0 player range", UpgradeCardType.PlayerRange, CardRarity.Rare, 3, floatAmount: 3f);
        AddCard("player_range_4", "Aim Marker", "+0.6 player range", UpgradeCardType.PlayerRange, CardRarity.Common, 14, floatAmount: 0.6f);
        AddCard("player_range_5", "Target Relay", "+2.4 player range", UpgradeCardType.PlayerRange, CardRarity.Uncommon, 4, floatAmount: 2.4f);
    }

    private void AddBaseCards()
    {
        AddCard("base_max_hp_1", "Thicker Crust", "+15 max base HP", UpgradeCardType.BaseMaxHealth, CardRarity.Common, 12, intAmount: 15);
        AddCard("base_max_hp_2", "Planetary Shielding", "+30 max base HP", UpgradeCardType.BaseMaxHealth, CardRarity.Uncommon, 7, intAmount: 30);
        AddCard("base_max_hp_3", "Core Reinforcement", "+50 max base HP", UpgradeCardType.BaseMaxHealth, CardRarity.Rare, 3, intAmount: 50);
        AddCard("base_heal_1", "Repair Crew", "Heal base by 20 HP", UpgradeCardType.BaseHeal, CardRarity.Common, 10, intAmount: 20);
        AddCard("base_heal_2", "Emergency Patch", "Heal base by 40 HP", UpgradeCardType.BaseHeal, CardRarity.Uncommon, 6, intAmount: 40);
        AddCard("base_heal_3", "Full Stabilizer", "Heal base by 70 HP", UpgradeCardType.BaseHeal, CardRarity.Rare, 3, intAmount: 70);
        AddCard("base_max_hp_4", "Iron Mantle", "+20 max base HP", UpgradeCardType.BaseMaxHealth, CardRarity.Common, 9, intAmount: 20);
        AddCard("base_heal_4", "Quick Sealant", "Heal base by 12 HP", UpgradeCardType.BaseHeal, CardRarity.Common, 14, intAmount: 12);
    }

    private void AddTowerBuildCards()
    {
        AddCard(
            "tower_build_rocket",
            "Build Rocket Tower",
            "Slower tower with heavier shots",
            UpgradeCardType.BuildTower,
            CardRarity.Rare,
            4,
            towerDefinition: new TowerDefinition(TowerDefinition.RocketTowerName, 8, 1.6f, 8f, new Color(0.25f, 0.85f, 1f)));

        AddCard(
            "tower_build_arc_nexus",
            "Build Arc Nexus Tower",
            "Add an auto tower to a free slot",
            UpgradeCardType.BuildTower,
            CardRarity.Uncommon,
            8,
            towerDefinition: new TowerDefinition(TowerDefinition.ArcNexusTowerName, 4, 1.1f, 9f, new Color(1f, 0.55f, 0.2f)));

        AddCard(
            "tower_build_rail",
            "Build Rail Tower",
            "Precise tower with heavier shots",
            UpgradeCardType.BuildTower,
            CardRarity.Rare,
            4,
            towerDefinition: new TowerDefinition(TowerDefinition.RailTowerName, 8, 1.6f, 9f, new Color(0.45f, 1f, 0.45f)));

        AddCard(
            "tower_build_hive",
            "Build Hive Tower",
            "Fast tower with lighter shots",
            UpgradeCardType.BuildTower,
            CardRarity.Rare,
            4,
            towerDefinition: new TowerDefinition(TowerDefinition.HiveTowerName, 3, 0.65f, 7.5f, new Color(0.65f, 0.45f, 1f)));
    }

    private void AddTowerUpgradeCards()
    {
        AddCard("tower_damage_1", "Tower Calibration", "+2 damage to all towers", UpgradeCardType.TowerDamage, CardRarity.Common, 12, intAmount: 2);
        AddCard("tower_damage_2", "Tower Overcharge", "+4 damage to all towers", UpgradeCardType.TowerDamage, CardRarity.Uncommon, 7, intAmount: 4);
        AddCard("tower_damage_3", "Tower Kill Grid", "+7 damage to all towers", UpgradeCardType.TowerDamage, CardRarity.Rare, 3, intAmount: 7);

        AddCard("tower_fire_rate_1", "Faster Servos", "-0.05s tower fire delay", UpgradeCardType.TowerFireRate, CardRarity.Common, 11, floatAmount: 0.05f);
        AddCard("tower_fire_rate_2", "Linked Chambers", "-0.10s tower fire delay", UpgradeCardType.TowerFireRate, CardRarity.Uncommon, 6, floatAmount: 0.1f);
        AddCard("tower_fire_rate_3", "Machine Choir", "-0.15s tower fire delay", UpgradeCardType.TowerFireRate, CardRarity.Rare, 3, floatAmount: 0.15f);

        AddCard("tower_range_1", "Tower Optics", "+1.0 range to all towers", UpgradeCardType.TowerRange, CardRarity.Common, 10, floatAmount: 1f);
        AddCard("tower_range_2", "Orbit Lens", "+1.8 range to all towers", UpgradeCardType.TowerRange, CardRarity.Uncommon, 5, floatAmount: 1.8f);
        AddCard("tower_range_3", "Deep Radar", "+3.0 range to all towers", UpgradeCardType.TowerRange, CardRarity.Rare, 2, floatAmount: 3f);
        AddCard("tower_damage_4", "Shared Ammo", "+1 damage to all towers", UpgradeCardType.TowerDamage, CardRarity.Common, 15, intAmount: 1);
        AddCard("tower_fire_rate_4", "Greased Gears", "-0.03s tower fire delay", UpgradeCardType.TowerFireRate, CardRarity.Common, 14, floatAmount: 0.03f);
        AddCard("tower_range_4", "Raised Platforms", "+0.6 range to all towers", UpgradeCardType.TowerRange, CardRarity.Common, 13, floatAmount: 0.6f);
    }

    private void AddCard(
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
        cardPool.Add(new CardDefinition(id, title, description, type, rarity, weight, intAmount, floatAmount, towerDefinition));
    }
}
