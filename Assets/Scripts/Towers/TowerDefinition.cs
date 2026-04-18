using System;
using UnityEngine;

[Serializable]
public class TowerDefinition
{
    public const string RocketTowerName = "Rocket Tower";
    public const string ArcNexusTowerName = "Arc Nexus Tower";
    public const string RailTowerName = "Rail Tower";
    public const string HiveTowerName = "Hive Tower";

    [SerializeField] private string displayName = "Tower";
    [SerializeField] private int damage = 4;
    [SerializeField] private float fireInterval = 1f;
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private Color color = new Color(0.25f, 0.85f, 1f);

    public string DisplayName => displayName;
    public int Damage => damage;
    public float FireInterval => fireInterval;
    public float AttackRange => attackRange;
    public Color Color => color;

    public TowerDefinition()
    {
    }

    public TowerDefinition(string displayName, int damage, float fireInterval, float attackRange, Color color)
    {
        this.displayName = displayName;
        this.damage = damage;
        this.fireInterval = fireInterval;
        this.attackRange = attackRange;
        this.color = color;
    }
}
