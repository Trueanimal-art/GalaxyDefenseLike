using UnityEngine;

public class TowerController : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectilesContainer;
    [SerializeField] private float fireInterval = 1f;
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private int projectileDamage = 4;

    private float fireTimer;

    public int ProjectileDamage => projectileDamage;
    public float FireInterval => fireInterval;
    public float AttackRange => attackRange;

    public void Configure(TowerDefinition definition, GameObject projectilePrefab, Transform projectilesContainer)
    {
        this.projectilePrefab = projectilePrefab;
        this.projectilesContainer = projectilesContainer;

        if (definition != null)
        {
            projectileDamage = definition.Damage;
            fireInterval = definition.FireInterval;
            attackRange = definition.AttackRange;
        }
    }

    private void Update()
    {
        fireTimer += Time.deltaTime;

        if (fireTimer < fireInterval)
            return;

        Transform target = FindClosestEnemy();

        if (target == null)
            return;

        ShootAtTarget(target);
        fireTimer = 0f;
    }

    public void IncreaseDamage(int amount)
    {
        projectileDamage += amount;
        Debug.Log($"{name} damage increased to: {projectileDamage}");
    }

    public void ReduceFireInterval(float amount)
    {
        fireInterval = Mathf.Max(0.15f, fireInterval - amount);
        Debug.Log($"{name} fire interval reduced to: {fireInterval}");
    }

    public void IncreaseAttackRange(float amount)
    {
        attackRange += amount;
        Debug.Log($"{name} attack range increased to: {attackRange}");
    }

    private Transform FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        Transform closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < closestDistance && distance <= attackRange)
            {
                closestDistance = distance;
                closestEnemy = enemy.transform;
            }
        }

        return closestEnemy;
    }

    private void ShootAtTarget(Transform target)
    {
        if (projectilePrefab == null)
        {
            Debug.LogError($"{name}: projectile prefab is not assigned.");
            return;
        }

        Vector3 firePosition = transform.position + Vector3.up * 0.35f;
        GameObject projectileObject = Instantiate(projectilePrefab, firePosition, Quaternion.identity);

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
}
