using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Legacy Fallback")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Pool")]
    [SerializeField] private List<EnemySpawnEntry> enemyPrefabs = new List<EnemySpawnEntry>();

    [Header("Spawn Settings")]
    [SerializeField] private Transform enemiesContainer;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float spawnRangeX = 3.5f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        GameObject selectedPrefab = GetEnemyPrefab();

        if (selectedPrefab == null)
        {
            Debug.LogError("EnemySpawner: no enemy prefab is assigned.");
            return;
        }

        float randomX = UnityEngine.Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0f);

        GameObject enemy = Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);

        if (enemiesContainer != null)
        {
            enemy.transform.SetParent(enemiesContainer);
        }

        if (!enemy.CompareTag("Enemy"))
        {
            enemy.tag = "Enemy";
        }

        EnemyMover enemyMover = enemy.GetComponent<EnemyMover>();

        if (enemyMover != null)
        {
            enemyMover.SetMoveDirection(Vector2.down);
        }
    }

    private GameObject GetEnemyPrefab()
    {
        int totalWeight = 0;

        if (enemyPrefabs != null)
        {
            foreach (EnemySpawnEntry entry in enemyPrefabs)
            {
                if (entry != null && entry.Prefab != null && entry.Weight > 0)
                {
                    totalWeight += entry.Weight;
                }
            }
        }

        if (totalWeight <= 0)
        {
            return enemyPrefab;
        }

        int roll = UnityEngine.Random.Range(0, totalWeight);

        foreach (EnemySpawnEntry entry in enemyPrefabs)
        {
            if (entry == null || entry.Prefab == null || entry.Weight <= 0)
            {
                continue;
            }

            roll -= entry.Weight;

            if (roll < 0)
            {
                return entry.Prefab;
            }
        }

        return enemyPrefab;
    }

    [System.Serializable]
    private class EnemySpawnEntry
    {
        [SerializeField] private GameObject prefab;
        [Min(0)]
        [SerializeField] private int weight = 1;

        public GameObject Prefab => prefab;
        public int Weight => weight;
    }
}
