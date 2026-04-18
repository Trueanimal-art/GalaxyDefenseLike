using System;
using System.Collections.Generic;
using UnityEngine;

public class TowerManager : MonoBehaviour
{
    [Header("Runtime Setup")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectilesContainer;

    [Header("Slots")]
    [SerializeField] private TowerSlot[] slots = new TowerSlot[4];

    [Header("Tower Prefabs")]
    [SerializeField] private List<TowerPrefabReference> towerPrefabs = new List<TowerPrefabReference>
    {
        new TowerPrefabReference(TowerDefinition.RocketTowerName),
        new TowerPrefabReference(TowerDefinition.ArcNexusTowerName),
        new TowerPrefabReference(TowerDefinition.RailTowerName),
        new TowerPrefabReference(TowerDefinition.HiveTowerName)
    };

    public int BuiltTowerCount
    {
        get
        {
            int count = 0;

            if (slots == null)
            {
                return count;
            }

            foreach (TowerSlot slot in slots)
            {
                if (slot != null && slot.IsOccupied)
                {
                    count++;
                }
            }

            return count;
        }
    }

    public bool HasBuiltTower => BuiltTowerCount > 0;
    public bool HasFreeSlot => GetFirstFreeSlot() != null;

    public bool CanBuildTower(TowerDefinition definition)
    {
        return definition != null && HasFreeSlot && !IsTowerBuilt(definition);
    }

    public bool IsTowerBuilt(TowerDefinition definition)
    {
        return definition != null && IsTowerBuilt(definition.DisplayName);
    }

    public bool IsTowerBuilt(string displayName)
    {
        if (slots == null)
        {
            return false;
        }

        string normalizedDisplayName = NormalizeName(displayName);

        if (string.IsNullOrEmpty(normalizedDisplayName))
        {
            return false;
        }

        foreach (TowerSlot slot in slots)
        {
            if (slot == null || slot.Tower == null)
            {
                continue;
            }

            if (string.Equals(NormalizeName(slot.Tower.name), normalizedDisplayName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    public void Configure(GameObject projectilePrefab, Transform projectilesContainer)
    {
        this.projectilePrefab = projectilePrefab;
        this.projectilesContainer = projectilesContainer;
    }

    public void Initialize()
    {
        if (slots == null || slots.Length == 0)
        {
            Debug.LogWarning($"{nameof(TowerManager)} has no tower slots assigned.");
            return;
        }

        if (slots.Length != 4)
        {
            Debug.LogWarning($"{nameof(TowerManager)} expects 4 tower slots, but has {slots.Length} assigned.");
        }
    }

    public bool TryBuildNextTower(TowerDefinition definition)
    {
        if (definition == null)
        {
            Debug.LogError("Cannot build tower without a tower definition.");
            return false;
        }

        if (IsTowerBuilt(definition))
        {
            Debug.Log($"Tower already built: {definition.DisplayName}");
            return false;
        }

        TowerSlot freeSlot = GetFirstFreeSlot();

        if (freeSlot == null)
        {
            Debug.Log("No free tower slots.");
            return false;
        }

        TowerController towerPrefab = GetTowerPrefab(definition);

        if (towerPrefab == null)
        {
            Debug.LogError($"No tower prefab assigned for {definition.DisplayName}. {GetPrefabConfigurationSummary()}");
            return false;
        }

        TowerController tower = Instantiate(towerPrefab, freeSlot.Position, Quaternion.identity, transform);
        tower.name = definition.DisplayName;
        tower.Configure(definition, projectilePrefab, projectilesContainer);
        freeSlot.SetTower(tower);

        Debug.Log($"Built tower: {definition.DisplayName}");
        return true;
    }

    public void IncreaseAllTowerDamage(int amount)
    {
        if (slots == null)
            return;

        foreach (TowerSlot slot in slots)
        {
            if (slot != null && slot.Tower != null)
            {
                slot.Tower.IncreaseDamage(amount);
            }
        }
    }

    public void ReduceAllTowerFireIntervals(float amount)
    {
        if (slots == null)
            return;

        foreach (TowerSlot slot in slots)
        {
            if (slot != null && slot.Tower != null)
            {
                slot.Tower.ReduceFireInterval(amount);
            }
        }
    }

    public void IncreaseAllTowerRanges(float amount)
    {
        if (slots == null)
            return;

        foreach (TowerSlot slot in slots)
        {
            if (slot != null && slot.Tower != null)
            {
                slot.Tower.IncreaseAttackRange(amount);
            }
        }
    }

    private TowerSlot GetFirstFreeSlot()
    {
        if (slots == null)
        {
            return null;
        }

        foreach (TowerSlot slot in slots)
        {
            if (slot != null && !slot.IsOccupied)
            {
                return slot;
            }
        }

        return null;
    }

    private TowerController GetTowerPrefab(TowerDefinition definition)
    {
        if (definition != null && towerPrefabs != null)
        {
            foreach (TowerPrefabReference prefabReference in towerPrefabs)
            {
                if (prefabReference != null && prefabReference.Matches(definition.DisplayName))
                {
                    return prefabReference.Prefab;
                }
            }
        }

        return null;
    }

    private string GetPrefabConfigurationSummary()
    {
        if (towerPrefabs == null || towerPrefabs.Count == 0)
        {
            return "Tower Prefabs list is empty.";
        }

        List<string> entries = new List<string>();

        foreach (TowerPrefabReference prefabReference in towerPrefabs)
        {
            if (prefabReference == null)
                continue;

            entries.Add(prefabReference.GetSummary());
        }

        return $"Configured refs on {name}: {string.Join(", ", entries)}.";
    }

    private static string NormalizeName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            return string.Empty;
        }

        return displayName
            .Replace("_", string.Empty)
            .Replace(" ", string.Empty)
            .Trim();
    }

    [Serializable]
    private class TowerPrefabReference
    {
        [SerializeField] private string towerDisplayName;
        [SerializeField] private TowerController prefab;

        public TowerController Prefab => prefab;

        public TowerPrefabReference()
        {
        }

        public TowerPrefabReference(string towerDisplayName)
        {
            this.towerDisplayName = towerDisplayName;
        }

        public bool Matches(string displayName)
        {
            return string.Equals(NormalizeName(towerDisplayName), NormalizeName(displayName), StringComparison.OrdinalIgnoreCase);
        }

        public string GetSummary()
        {
            string displayName = string.IsNullOrWhiteSpace(towerDisplayName) ? "<empty name>" : towerDisplayName;
            string prefabName = prefab != null ? prefab.name : "<missing prefab>";

            return $"{displayName} -> {prefabName}";
        }

    }
}
