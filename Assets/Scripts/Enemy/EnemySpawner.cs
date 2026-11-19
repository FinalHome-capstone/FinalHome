using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 4f;
    [SerializeField] private int maxEnemies = 5;

    private float nextSpawnTime;

    private void Update()
    {
        if (Time.time < nextSpawnTime)
        {
            return;
        }

        int currentEnemeyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;

        if (currentEnemeyCount >= maxEnemies)
        {
            return;
        }

        spawnEnemy();

        nextSpawnTime = Time.time + spawnInterval;
    }

    private void spawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            return;
        }

        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        if (enemyPrefab == null)
        {
            return;
        }

        int randomIndex = Random.Range(0, spawnPoints.Length);

        Instantiate(enemyPrefab, spawnPoints[randomIndex].position, Quaternion.identity);
    }
}
