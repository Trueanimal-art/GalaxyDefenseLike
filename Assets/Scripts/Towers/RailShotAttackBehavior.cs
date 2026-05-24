using UnityEngine;

public class RailShotAttackBehavior : TowerAttackBehavior
{
    [Header("Rail Shot")]
    [SerializeField] private int damageBonus = 12;
    [SerializeField] private bool prioritizeEliteEnemies = true;

    [Header("Visual")]
    [SerializeField] private float beamDuration = 0.06f;
    [SerializeField] private Color beamColor = new Color(0.65f, 1f, 0.55f);
    [SerializeField] private float beamWidth = 0.05f;

    public override Transform SelectTarget(Transform defaultTarget)
    {
        if (!prioritizeEliteEnemies || tower == null)
        {
            return defaultTarget;
        }

        GameObject[] enemies = tower.FindEnemiesInRange(tower.AttackRange);
        Transform eliteTarget = null;
        int highestSegmentHealth = -1;

        foreach (GameObject enemy in enemies)
        {
            EliteEnemyHealth eliteEnemy = enemy.GetComponent<EliteEnemyHealth>();

            if (eliteEnemy == null)
            {
                continue;
            }

            if (eliteEnemy.CurrentHealth > highestSegmentHealth)
            {
                highestSegmentHealth = eliteEnemy.CurrentHealth;
                eliteTarget = enemy.transform;
            }
        }

        return eliteTarget != null ? eliteTarget : defaultTarget;
    }

    public override void Attack(Transform target)
    {
        if (target == null || tower == null)
        {
            return;
        }

        EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(tower.ProjectileDamage + damageBonus);
        }

        DrawBeam(tower.FirePosition, target.position);
    }

    private void DrawBeam(Vector3 start, Vector3 end)
    {
        GameObject beamObject = new GameObject("RailBeam");
        LineRenderer lineRenderer = beamObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.startWidth = beamWidth;
        lineRenderer.endWidth = beamWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = beamColor;
        lineRenderer.endColor = beamColor;
        lineRenderer.sortingOrder = 7;

        Destroy(beamObject, beamDuration);
    }
}
