using UnityEngine;

public class RocketAoeAttackBehavior : TowerAttackBehavior
{
    [Header("Rocket")]
    [SerializeField] private GameObject rocketPrefab;
    [SerializeField] private float projectileSpeed = 5f;
    [SerializeField] private float splashRadius = 1.4f;

    public override void Attack(Transform target)
    {
        if (target == null || tower == null)
        {
            return;
        }

        GameObject prefab = GetRocketPrefab();
        GameObject projectileObject = TowerObjectPool.Spawn(prefab, tower.FirePosition, Quaternion.identity, tower.ProjectilesContainer);
        TowerProjectile projectile = projectileObject.GetComponent<TowerProjectile>();

        projectile.Configure(target, tower.ProjectileDamage, projectileSpeed, splashRadius, TowerProjectileImpactMode.Area);
    }

    private GameObject GetRocketPrefab()
    {
        if (rocketPrefab != null && rocketPrefab.GetComponent<TowerProjectile>() != null)
        {
            return rocketPrefab;
        }

        return TowerProjectileFactory.GetRocketProjectilePrefab();
    }
}
