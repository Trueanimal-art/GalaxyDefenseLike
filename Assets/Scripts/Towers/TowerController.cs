using UnityEngine;

public class TowerController : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectilesContainer;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 1f;
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private int projectileDamage = 4;
    [SerializeField] private TowerAttackBehavior attackBehavior;

    private float fireTimer;

    public int ProjectileDamage => projectileDamage;
    public float FireInterval => fireInterval;
    public float AttackRange => attackRange;
    public GameObject ProjectilePrefab => projectilePrefab;
    public Transform ProjectilesContainer => projectilesContainer;
    public Vector3 FirePosition => firePoint != null ? firePoint.position : transform.position + Vector3.up * 0.35f;

    private void Awake()
    {
        EnsureRuntimeReferences();
    }

    public void Configure(TowerDefinition definition, GameObject projectilePrefab, Transform projectilesContainer)
    {
        EnsureRuntimeReferences();

        this.projectilePrefab = projectilePrefab;
        this.projectilesContainer = projectilesContainer;

        if (definition != null)
        {
            projectileDamage = definition.Damage;
            fireInterval = definition.FireInterval;
            attackRange = definition.AttackRange;
        }

        if (attackBehavior != null)
        {
            attackBehavior.Initialize(this);
        }
    }

    private void Update()
    {
        EnsureRuntimeReferences();

        if (attackBehavior != null)
        {
            attackBehavior.Tick(Time.deltaTime);

            if (!attackBehavior.UsesTowerCooldown)
            {
                return;
            }
        }

        fireTimer += Time.deltaTime;

        if (fireTimer < fireInterval)
            return;

        Transform target = FindClosestEnemy();

        if (attackBehavior != null)
        {
            target = attackBehavior.SelectTarget(target);
        }

        if (target == null)
            return;

        if (attackBehavior != null)
        {
            attackBehavior.Attack(target);
        }
        else
        {
            ShootAtTarget(target);
        }

        fireTimer = 0f;
    }

    public void IncreaseDamage(int amount)
    {
        projectileDamage += amount;
        if (attackBehavior != null)
        {
            attackBehavior.OnDamageUpgraded(amount);
        }

        Debug.Log($"{name} damage increased to: {projectileDamage}");
    }

    public void ReduceFireInterval(float amount)
    {
        fireInterval = Mathf.Max(0.15f, fireInterval - amount);
        if (attackBehavior != null)
        {
            attackBehavior.OnFireIntervalReduced(amount);
        }

        Debug.Log($"{name} fire interval reduced to: {fireInterval}");
    }

    public void IncreaseAttackRange(float amount)
    {
        attackRange += amount;
        if (attackBehavior != null)
        {
            attackBehavior.OnRangeIncreased(amount);
        }

        Debug.Log($"{name} attack range increased to: {attackRange}");
    }

    public Transform FindClosestEnemy()
    {
        return FindClosestEnemy(attackRange);
    }

    public Transform FindClosestEnemy(float range)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        Transform closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            if (!IsValidEnemy(enemy))
            {
                continue;
            }

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < closestDistance && distance <= range)
            {
                closestDistance = distance;
                closestEnemy = enemy.transform;
            }
        }

        return closestEnemy;
    }

    public GameObject[] FindEnemiesInRange(float range)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        int validCount = 0;

        for (int i = 0; i < enemies.Length; i++)
        {
            GameObject enemy = enemies[i];

            if (IsValidEnemy(enemy) && Vector2.Distance(transform.position, enemy.transform.position) <= range)
            {
                enemies[validCount] = enemy;
                validCount++;
            }
        }

        GameObject[] result = new GameObject[validCount];

        for (int i = 0; i < validCount; i++)
        {
            result[i] = enemies[i];
        }

        return result;
    }

    public bool IsEnemyInRange(Transform target, float range)
    {
        return target != null && Vector2.Distance(transform.position, target.position) <= range;
    }

    private void ShootAtTarget(Transform target)
    {
        if (projectilePrefab == null)
        {
            Debug.LogError($"{name}: projectile prefab is not assigned.");
            return;
        }

        GameObject projectileObject = Instantiate(projectilePrefab, FirePosition, Quaternion.identity);

        if (projectilesContainer != null)
        {
            projectileObject.transform.SetParent(projectilesContainer);
        }

        Projectile projectile = projectileObject.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.SetDamage(projectileDamage);
            projectile.SetTarget(target);
        }
    }

    private void EnsureRuntimeReferences()
    {
        if (attackBehavior == null)
        {
            attackBehavior = GetComponent<TowerAttackBehavior>();

            if (attackBehavior != null)
            {
                attackBehavior.Initialize(this);
            }
        }

        if (firePoint == null)
        {
            Transform foundFirePoint = transform.Find("FirePoint");

            if (foundFirePoint != null)
            {
                firePoint = foundFirePoint;
            }
        }
    }

    private static bool IsValidEnemy(GameObject enemy)
    {
        return enemy != null && enemy.activeInHierarchy && enemy.GetComponent<EnemyHealth>() != null;
    }
}
