using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform enemiesContainer;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float spawnRangeX = 3.5f;

    [Header("Direction Settings")]
    [SerializeField] private float minAngle = -25f;
    [SerializeField] private float maxAngle = 25f;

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
        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner: enemyPrefab is not assigned.");
            return;
        }

        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0f);

        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        if (enemiesContainer != null)
        {
            enemy.transform.SetParent(enemiesContainer);
        }

        EnemyMover enemyMover = enemy.GetComponent<EnemyMover>();

        if (enemyMover != null)
        {
            float randomAngle = Random.Range(minAngle, maxAngle);
            Vector2 direction = Quaternion.Euler(0f, 0f, randomAngle) * Vector2.down;
            enemyMover.SetMoveDirection(direction);
        }
    }
}