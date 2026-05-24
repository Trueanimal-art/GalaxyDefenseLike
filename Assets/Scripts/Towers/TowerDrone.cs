using UnityEngine;

public class TowerDrone : MonoBehaviour
{
    private HiveTowerController hive;
    private Transform target;
    private float fireTimer;
    private float angle;
    private int damage;
    private float fireInterval;
    private float orbitRadius;
    private float orbitSpeed;
    private float attackRange;
    private float projectileSpeed;

    public void Configure(
        HiveTowerController owner,
        int index,
        int droneDamage,
        float droneFireInterval,
        float droneOrbitRadius,
        float droneOrbitSpeed,
        float droneAttackRange,
        float droneProjectileSpeed)
    {
        hive = owner;
        damage = Mathf.Max(0, droneDamage);
        fireInterval = Mathf.Max(0.15f, droneFireInterval);
        orbitRadius = Mathf.Max(0.1f, droneOrbitRadius);
        orbitSpeed = droneOrbitSpeed;
        attackRange = Mathf.Max(0.5f, droneAttackRange);
        projectileSpeed = Mathf.Max(0.1f, droneProjectileSpeed);
        angle = index * 137.5f;
    }

    private void Update()
    {
        if (hive == null)
        {
            return;
        }

        if (!IsTargetValid())
        {
            target = hive.FindDroneTarget(transform.position);
        }

        MoveAroundTarget();
        UpdateShooting();
    }

    private void MoveAroundTarget()
    {
        angle += orbitSpeed * Time.deltaTime;

        Vector3 center = target != null ? target.position : hive.transform.position;
        Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0f) * orbitRadius;
        transform.position = center + offset;
    }

    private void UpdateShooting()
    {
        fireTimer += Time.deltaTime;

        if (fireTimer < fireInterval || target == null)
        {
            return;
        }

        fireTimer = 0f;
        Shoot();
    }

    private void Shoot()
    {
        GameObject prefab = TowerProjectileFactory.GetDirectProjectilePrefab();
        GameObject projectileObject = TowerObjectPool.Spawn(prefab, transform.position, Quaternion.identity, null);
        TowerProjectile projectile = projectileObject.GetComponent<TowerProjectile>();

        projectile.Configure(target, damage, projectileSpeed, 0f, TowerProjectileImpactMode.Direct);
    }

    private bool IsTargetValid()
    {
        if (target == null || !target.gameObject.activeInHierarchy || target.GetComponent<EnemyHealth>() == null)
        {
            return false;
        }

        return Vector2.Distance(hive.transform.position, target.position) <= attackRange;
    }
}
