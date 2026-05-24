using System.Collections.Generic;
using UnityEngine;

public class HiveTowerController : TowerAttackBehavior
{
    [Header("Activation")]
    [SerializeField] private float activationRange = 5f;
    [SerializeField] private float rotationSpeed = 180f;

    [Header("Drones")]
    [SerializeField] private TowerDrone dronePrefab;
    [SerializeField] private int droneCount = 3;
    [SerializeField] private int maxDroneCount = 15;
    [SerializeField] private int droneDamage = 2;
    [SerializeField] private float droneFireInterval = 0.75f;
    [SerializeField] private float droneOrbitRadius = 0.65f;
    [SerializeField] private float droneOrbitSpeed = 180f;
    [SerializeField] private float droneAttackRange = 5.5f;
    [SerializeField] private float droneProjectileSpeed = 8f;

    private readonly List<TowerDrone> drones = new List<TowerDrone>();
    private bool isActive;

    public override bool UsesTowerCooldown => false;

    public override void Tick(float deltaTime)
    {
        if (tower == null)
        {
            return;
        }

        if (!isActive)
        {
            isActive = tower.FindClosestEnemy(activationRange) != null;

            if (!isActive)
            {
                return;
            }
        }

        transform.Rotate(0f, 0f, rotationSpeed * deltaTime);
        EnsureDroneCount();
    }

    public override void Attack(Transform target)
    {
    }

    public Transform FindDroneTarget(Vector3 dronePosition)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closestTarget = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null || !enemy.activeInHierarchy || enemy.GetComponent<EnemyHealth>() == null)
            {
                continue;
            }

            float distanceFromTower = Vector2.Distance(tower.transform.position, enemy.transform.position);
            float distanceFromDrone = Vector2.Distance(dronePosition, enemy.transform.position);

            if (distanceFromTower <= droneAttackRange && distanceFromDrone < closestDistance)
            {
                closestDistance = distanceFromDrone;
                closestTarget = enemy.transform;
            }
        }

        return closestTarget;
    }

    public override void OnDamageUpgraded(int amount)
    {
        droneDamage += amount;
        ReconfigureDrones();
    }

    public override void OnFireIntervalReduced(float amount)
    {
        droneFireInterval = Mathf.Max(0.15f, droneFireInterval - amount);
        ReconfigureDrones();
    }

    public override void OnRangeIncreased(float amount)
    {
        activationRange += amount;
        droneAttackRange += amount;
        ReconfigureDrones();
    }

    private void EnsureDroneCount()
    {
        int targetCount = Mathf.Clamp(droneCount, 0, maxDroneCount);

        while (drones.Count < targetCount)
        {
            TowerDrone drone = CreateDrone(drones.Count);
            drones.Add(drone);
        }

        for (int i = 0; i < drones.Count; i++)
        {
            bool shouldBeActive = i < targetCount;

            if (drones[i] != null && drones[i].gameObject.activeSelf != shouldBeActive)
            {
                drones[i].gameObject.SetActive(shouldBeActive);
            }
        }
    }

    private TowerDrone CreateDrone(int index)
    {
        TowerDrone drone;

        if (dronePrefab != null)
        {
            drone = Instantiate(dronePrefab, transform.position, Quaternion.identity, transform);
        }
        else
        {
            drone = CreateFallbackDrone();
        }

        ConfigureDrone(drone, index);
        return drone;
    }

    private TowerDrone CreateFallbackDrone()
    {
        GameObject droneObject = new GameObject("HiveDrone");
        droneObject.transform.SetParent(transform);
        droneObject.transform.position = transform.position;
        droneObject.transform.localScale = Vector3.one * 0.18f;

        SpriteRenderer spriteRenderer = droneObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateSprite();
        spriteRenderer.color = new Color(1f, 0.95f, 0.25f);
        spriteRenderer.sortingOrder = 5;

        return droneObject.AddComponent<TowerDrone>();
    }

    private void ConfigureDrone(TowerDrone drone, int index)
    {
        if (drone == null)
        {
            return;
        }

        drone.Configure(this, index, droneDamage, droneFireInterval, droneOrbitRadius, droneOrbitSpeed, droneAttackRange, droneProjectileSpeed);
    }

    private void ReconfigureDrones()
    {
        for (int i = 0; i < drones.Count; i++)
        {
            ConfigureDrone(drones[i], i);
        }
    }

    private static Sprite CreateSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;

        return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }
}
