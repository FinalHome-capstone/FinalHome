using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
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
        if (enemyPrefab == null || spawnPoints.Length == 0)
        {
            return;
        }

        int randomIndex = Random.Range(0, spawnPoints.Length);

        Instantiate(enemyPrefab, spawnPoints[randomIndex].position, Quaternion.identity);
    }
}
