using System.Collections.Generic;
using UnityEngine;

public class ChainLightningAttackBehavior : TowerAttackBehavior
{
    [Header("Chain")]
    [SerializeField] private int chainCount = 3;
    [SerializeField] private float chainRange = 2.5f;
    [Range(0.1f, 1f)]
    [SerializeField] private float chainFalloff = 0.65f;

    [Header("Visual")]
    [SerializeField] private float arcDuration = 0.08f;
    [SerializeField] private Color arcColor = new Color(0.35f, 0.9f, 1f);
    [SerializeField] private float arcWidth = 0.04f;

    public override void Attack(Transform target)
    {
        if (target == null || tower == null)
        {
            return;
        }

        List<Transform> hitTargets = new List<Transform>();
        Transform currentTarget = target;
        Vector3 previousPoint = tower.FirePosition;
        int currentDamage = tower.ProjectileDamage;

        for (int i = 0; i < chainCount && currentTarget != null && currentDamage > 0; i++)
        {
            EnemyHealth enemyHealth = currentTarget.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(currentDamage);
            }

            DrawArc(previousPoint, currentTarget.position);
            hitTargets.Add(currentTarget);
            previousPoint = currentTarget.position;
            currentTarget = FindNextChainTarget(currentTarget.position, hitTargets);
            currentDamage = Mathf.Max(1, Mathf.RoundToInt(currentDamage * chainFalloff));
        }
    }

    private Transform FindNextChainTarget(Vector3 origin, List<Transform> hitTargets)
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

            Transform enemyTransform = enemy.transform;

            if (hitTargets.Contains(enemyTransform))
            {
                continue;
            }

            float distanceFromArc = Vector2.Distance(origin, enemyTransform.position);
            float distanceFromTower = Vector2.Distance(tower.transform.position, enemyTransform.position);

            if (distanceFromArc < closestDistance && distanceFromArc <= chainRange && distanceFromTower <= tower.AttackRange)
            {
                closestDistance = distanceFromArc;
                closestTarget = enemyTransform;
            }
        }

        return closestTarget;
    }

    private void DrawArc(Vector3 start, Vector3 end)
    {
        GameObject arcObject = new GameObject("ChainLightningArc");
        LineRenderer lineRenderer = arcObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.startWidth = arcWidth;
        lineRenderer.endWidth = arcWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = arcColor;
        lineRenderer.endColor = arcColor;
        lineRenderer.sortingOrder = 6;

        Destroy(arcObject, arcDuration);
    }
}
