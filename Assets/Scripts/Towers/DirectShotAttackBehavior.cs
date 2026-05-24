using UnityEngine;

public class DirectShotAttackBehavior : TowerAttackBehavior
{
    [Header("Projectile")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 9f;

    public override void Attack(Transform target)
    {
        if (target == null || tower == null)
        {
            return;
        }

        GameObject prefab = GetProjectilePrefab();
        GameObject projectileObject = TowerObjectPool.Spawn(prefab, tower.FirePosition, Quaternion.identity, tower.ProjectilesContainer);
        TowerProjectile projectile = projectileObject.GetComponent<TowerProjectile>();

        projectile.Configure(target, tower.ProjectileDamage, projectileSpeed, 0f, TowerProjectileImpactMode.Direct);
    }

    private GameObject GetProjectilePrefab()
    {
        if (projectilePrefab != null && projectilePrefab.GetComponent<TowerProjectile>() != null)
        {
            return projectilePrefab;
        }

        return TowerProjectileFactory.GetDirectProjectilePrefab();
    }
}
