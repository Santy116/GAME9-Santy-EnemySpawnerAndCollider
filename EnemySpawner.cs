using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefab")]
    public GameObject enemyPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 3f;
    public int maxEnemyCount = 5;

    private float timer;
    private int currentEnemyCount;

    private void Start()
    {
        timer = spawnInterval;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            if (currentEnemyCount < maxEnemyCount)
            {
                SpawnEnemy();
            }

            timer = spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        GameObject newEnemy = Instantiate(
            enemyPrefab,
            transform.position,
            Quaternion.identity
        );

        Enemy2 enemyScript = newEnemy.GetComponent<Enemy2>();

        if (enemyScript != null)
        {
            enemyScript.spawner = this;
        }

        currentEnemyCount++;
    }

    public void EnemyDied()
    {
        currentEnemyCount--;

        if (currentEnemyCount < 0)
        {
            currentEnemyCount = 0;
        }
    }
}