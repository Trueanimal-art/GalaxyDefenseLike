using System.Collections.Generic;
using UnityEngine;

public class TowerManager : MonoBehaviour
{
    [Header("Runtime Setup")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectilesContainer;

    [Header("Slots")]
    [SerializeField]
    private Vector2[] slotPositions =
    {
        new Vector2(-3.2f, -6.15f),
        new Vector2(-1.8f, -6.15f),
        new Vector2(1.8f, -6.15f),
        new Vector2(3.2f, -6.15f)
    };

    [SerializeField] private Color emptySlotColor = new Color(1f, 1f, 1f, 0.22f);
    [SerializeField] private Color defaultTowerColor = new Color(0.25f, 0.85f, 1f);

    private readonly List<TowerSlot> slots = new List<TowerSlot>();
    private Sprite runtimeSprite;

    public int BuiltTowerCount
    {
        get
        {
            int count = 0;

            foreach (TowerSlot slot in slots)
            {
                if (slot.IsOccupied)
                {
                    count++;
                }
            }

            return count;
        }
    }

    public bool HasBuiltTower => BuiltTowerCount > 0;
    public bool HasFreeSlot => GetFirstFreeSlot() != null;

    public void Configure(GameObject projectilePrefab, Transform projectilesContainer)
    {
        this.projectilePrefab = projectilePrefab;
        this.projectilesContainer = projectilesContainer;
    }

    public void Initialize()
    {
        if (slots.Count > 0)
            return;

        runtimeSprite = CreateRuntimeSprite();

        for (int i = 0; i < slotPositions.Length; i++)
        {
            GameObject slotView = CreateSpriteObject($"TowerSlot_{i + 1}", slotPositions[i], emptySlotColor, new Vector3(0.7f, 0.25f, 1f));
            slots.Add(new TowerSlot(slotPositions[i], slotView));
        }
    }

    public bool TryBuildNextTower(TowerDefinition definition)
    {
        TowerSlot freeSlot = GetFirstFreeSlot();

        if (freeSlot == null)
        {
            Debug.Log("No free tower slots.");
            return false;
        }

        TowerDefinition finalDefinition = definition ?? new TowerDefinition("Sentinel Tower", 4, 1.1f, 9f, defaultTowerColor);
        GameObject towerObject = CreateSpriteObject(finalDefinition.DisplayName, freeSlot.Position, finalDefinition.Color, new Vector3(0.45f, 0.85f, 1f));
        TowerController tower = towerObject.AddComponent<TowerController>();
        tower.Configure(finalDefinition, projectilePrefab, projectilesContainer);
        freeSlot.SetTower(tower);

        Debug.Log($"Built tower: {finalDefinition.DisplayName}");
        return true;
    }

    public void IncreaseAllTowerDamage(int amount)
    {
        foreach (TowerSlot slot in slots)
        {
            if (slot.Tower != null)
            {
                slot.Tower.IncreaseDamage(amount);
            }
        }
    }

    public void ReduceAllTowerFireIntervals(float amount)
    {
        foreach (TowerSlot slot in slots)
        {
            if (slot.Tower != null)
            {
                slot.Tower.ReduceFireInterval(amount);
            }
        }
    }

    public void IncreaseAllTowerRanges(float amount)
    {
        foreach (TowerSlot slot in slots)
        {
            if (slot.Tower != null)
            {
                slot.Tower.IncreaseAttackRange(amount);
            }
        }
    }

    private TowerSlot GetFirstFreeSlot()
    {
        foreach (TowerSlot slot in slots)
        {
            if (!slot.IsOccupied)
            {
                return slot;
            }
        }

        return null;
    }

    private GameObject CreateSpriteObject(string objectName, Vector2 position, Color color, Vector3 scale)
    {
        GameObject spriteObject = new GameObject(objectName);
        spriteObject.transform.SetParent(transform);
        spriteObject.transform.position = new Vector3(position.x, position.y, 0f);
        spriteObject.transform.localScale = scale;

        SpriteRenderer spriteRenderer = spriteObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = runtimeSprite;
        spriteRenderer.color = color;
        spriteRenderer.sortingOrder = 2;

        return spriteObject;
    }

    private Sprite CreateRuntimeSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;

        return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }
}
