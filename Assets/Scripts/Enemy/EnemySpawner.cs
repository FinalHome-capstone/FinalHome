
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private GameObject[] enemyPrefabs;
    //[SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 4f; // also in use for death delay
    [SerializeField] private int maxEnemies = 5;

    [SerializeField] float minRadius = 12f;
    [SerializeField] float maxRadius = 40f;
    [SerializeField] float despawnRadius = 50f;
    [SerializeField] float deathAvoidRadius = 1f;
    [SerializeField] float deathAvoidTime = 10f;

    readonly List<GameObject> aliveEnemies = new();
    readonly List<(Vector2 pos, float time)> recentDeaths = new();

    private Camera mainCamera;

    private float nextSpawnTime;

    private void Start()
    {
        CleanAliveList();
        mainCamera = Camera.main;

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        nextSpawnTime = Time.time + spawnInterval;
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        CleanAliveList();
        CleanRecentDeaths();
        DespawnFarEnemies();

        if (Time.time < nextSpawnTime)
        {
            return;
        }

        if (aliveEnemies.Count >= maxEnemies)
        {
            nextSpawnTime = Mathf.Max(nextSpawnTime, Time.time + spawnInterval);
            return;
        }
        SpawnEnemy();

        nextSpawnTime = Time.time + spawnInterval;
    }

    private void SpawnEnemy()
    {
        int maxSpawnAttempt = 5;
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.Log("Error: no enemy prefab list");
            return;
        }

        GameObject enemyPrefab = ChooseEnemy();

        if (enemyPrefab == null)
        {
            Debug.Log("Error: no enemy prefab chosen");
            return;
        }
        Vector2 spawnPosition = FindSpawnPoint(maxSpawnAttempt);
        if (spawnPosition == Vector2.zero)
        {
            Debug.Log("Error: no position");
            return; 
        }

        //int randomIndex = Random.Range(0, spawnPoints.Length);

        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        aliveEnemies.Add(enemy);

        EnemySlime slime = enemy.GetComponent<EnemySlime>();
        if (slime != null)
        {
            slime.enemySpawner = this;
        }

        EnemyGolemLogic golem = enemy.GetComponent<EnemyGolemLogic>();
        if (golem != null)
        {
            golem.enemySpawner = this;
        }
    }

    private void CleanAliveList()
    {
        for (int i = aliveEnemies.Count - 1; i >= 0; i--)
        {
            if (aliveEnemies[i] == null)
            {
                aliveEnemies.RemoveAt(i);
            }
        }
    }

    private void CleanRecentDeaths()
    {
        for (int i = recentDeaths.Count - 1; i >= 0; i--)
        {
            if (Time.time - recentDeaths[i].time > deathAvoidTime)
            {
                recentDeaths.RemoveAt(i);
            }
        }
    }

    //called from enemies so public
    public void ReportDeath(Vector2 pos)
    {
        recentDeaths.Add((pos,Time.time));
        nextSpawnTime = Mathf.Max(nextSpawnTime, Time.time + spawnInterval);
    }

    private Vector2 FindSpawnPoint(int tries)
    {
        Vector2 playerPos = player.position;

        Vector2 direction, candidate;
        float distance;

        for(int i =0; i < tries; i++)
        {
            direction = Random.insideUnitCircle.normalized;
            distance = Random.Range(minRadius, maxRadius);
            candidate = playerPos + direction * distance;

            if (Physics2D.OverlapCircle(candidate, deathAvoidRadius, groundLayer) != null)
            {
                continue;
            }

            if (IsOnScreen(candidate))
            {
                continue;
            }

            if (IsNearRecentDeath(candidate))
            {
                continue;
            }

            return candidate;
        }
        
        return Vector2.zero;
    }

    private bool IsOnScreen(Vector2 position)
    {
        if (mainCamera == null)
        {
            return false;
        }

        Vector3 viewport = mainCamera.WorldToViewportPoint(position);
        const float margin = 0.05f; // a little extra so enemies don't pop in at the edge
        return viewport.x > -margin && viewport.x < 1f + margin &&
               viewport.y > -margin && viewport.y < 1f + margin;
    }

    private bool IsNearRecentDeath(Vector2 position)
    {
        float sqrRadius = deathAvoidRadius * deathAvoidRadius;
        foreach ((Vector2 pos, float time) death in recentDeaths)
        {
            if ((death.pos - position).sqrMagnitude < sqrRadius)
            {
                return true;
            }
        }
        return false;
    }

    private void DespawnFarEnemies()
    {
        float sqrDespawn = despawnRadius * despawnRadius;
        for (int i = aliveEnemies.Count - 1; i >= 0; i--)
        {
            GameObject enemy = aliveEnemies[i];
            if (((Vector2)enemy.transform.position - (Vector2)player.position).sqrMagnitude > sqrDespawn)
            {
                aliveEnemies.RemoveAt(i);
                Destroy(enemy);
            }
        }
    }

    private GameObject ChooseEnemy()
    {
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (player.position.y < 400)
        {
            enemyPrefab = enemyPrefabs[1];
        }else
        {
            enemyPrefab = enemyPrefabs[0];
        }
        return enemyPrefab;
    }

}
