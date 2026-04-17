using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float minX = -3.5f;
    [SerializeField] private float maxX = 3.5f;

    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform projectilesContainer;
    [SerializeField] private float fireInterval = 0.8f;
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private int projectileDamage = 5;

    private float fireTimer;

    public GameObject ProjectilePrefab => projectilePrefab;
    public Transform ProjectilesContainer => projectilesContainer;

    private void Update()
    {
        fireTimer += Time.deltaTime;

        bool isManualMode = Input.GetMouseButton(0);

        if (isManualMode)
        {
            HandleManualMovement();
            HandleManualShooting();
        }
        else
        {
            HandleAutoShooting();
        }
    }

    private void HandleManualMovement()
    {
        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);

        float clampedX = Mathf.Clamp(mouseWorldPosition.x, minX, maxX);

        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    private void HandleManualShooting()
    {
        if (fireTimer < fireInterval)
            return;

        ShootUp();
        fireTimer = 0f;
    }

    private void HandleAutoShooting()
    {
        if (fireTimer < fireInterval)
            return;

        Transform target = FindClosestEnemy();

        if (target != null)
        {
            ShootAtTarget(target);
            fireTimer = 0f;
        }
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
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogError("Projectile Prefab or FirePoint is not assigned.");
            return;
        }

        GameObject projectileObject = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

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

    private void ShootUp()
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogError("Projectile Prefab or FirePoint is not assigned.");
            return;
        }

        GameObject projectileObject = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        if (projectilesContainer != null)
        {
            projectileObject.transform.SetParent(projectilesContainer);
        }

        Projectile projectile = projectileObject.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.SetDamage(projectileDamage);
            projectile.SetDirection(Vector2.up);
        }
    }

    public void IncreaseDamage(int amount)
    {
        projectileDamage += amount;
        Debug.Log($"Player damage increased to: {projectileDamage}");
    }

    public void ReduceFireInterval(float amount)
    {
        fireInterval = Mathf.Max(0.15f, fireInterval - amount);

        Debug.Log($"Player fire interval reduced to: {fireInterval}");
    }

    public void IncreaseAttackRange(float amount)
    {
        attackRange += amount;
        Debug.Log($"Player attack range increased to: {attackRange}");
    }
}
