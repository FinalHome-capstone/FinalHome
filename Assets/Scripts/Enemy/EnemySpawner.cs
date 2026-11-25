
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Tilemap groundTilemap;

    [Header("Enemy Information")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private float spawnInterval = 4f; // also in use for death delay
    [SerializeField] private int maxEnemies = 5;

    [SerializeField] float minRadius = 12f;
    [SerializeField] float despawnRadius = 50f;
    [SerializeField] float deathAvoidRadius = 1f;
    [SerializeField] float deathAvoidTime = 10f;

    //SpawnPoints
    [Header("Spawn Points")]
    [SerializeField] private SpawnPointTrigger spawnPointPrefab;
    [SerializeField] private int pointSpacing = 6;
    [SerializeField] private int headroom = 3;
    [SerializeField] private float pointCooldown = 15f;
    //[SerializeField] private float triggerRadius = 25f;


    //Non Serialized
    readonly List<SpawnPointTrigger> spawnPoints = new();
    readonly List<GameObject> aliveEnemies = new();
    readonly List<(Vector2 pos, float time)> recentDeaths = new();

    private Camera mainCamera;
    private float nextSpawnTime;
    bool pointsBuilt;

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
        if (!pointsBuilt)
        {
            BuildSpawnPoints();
            if (!pointsBuilt) return;
        }

        if (player == null)
        {
            return;
        }

        CleanAliveList();
        CleanRecentDeaths();
        DespawnFarEnemies();
    }

    //--------Enemy-----------
    private GameObject SpawnEnemyAt(Vector2 spawnPosition)
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.Log("Error: no enemy prefab list");
            return null;
        }

        GameObject enemyPrefab = ChooseEnemy(spawnPosition);
        if (enemyPrefab == null)
        {
            Debug.Log("Error: no enemy prefab chosen");
            return null;
        }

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

        return enemy;
    }
    private GameObject ChooseEnemy(Vector2 spawnPosition)
    {
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (spawnPosition.y < 400)
        {
            enemyPrefab = enemyPrefabs[1];
        }
        else
        {
            enemyPrefab = enemyPrefabs[0];
        }
        return enemyPrefab;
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

    //--------Points-----------
    private void BuildSpawnPoints()
    {
        if (groundTilemap == null || spawnPointPrefab == null)
        {
            Debug.Log("Error: spawner missing tilemap or spawn point prefab");
            return;
        }

        foreach (SpawnPointTrigger sp in spawnPoints)
        {
            if (sp != null) Destroy(sp.gameObject);
        }
        spawnPoints.Clear();

        BoundsInt b = groundTilemap.cellBounds;

        for (int x = b.xMin; x < b.xMax; x += pointSpacing)
        {
            for (int y = b.yMin + 1; y < b.yMax - headroom; y++)
            {
                Vector3Int cell = new(x, y, 0);
                if (!IsValidFloor(cell)) continue;

                CreateSpawnPoint(cell);
                y += headroom;
            }
        }
        pointsBuilt = spawnPoints.Count > 0;
        Debug.Log($"EnemySpawner: built {spawnPoints.Count} spawn points, bounds {b}");
    }

    private bool IsValidFloor(Vector3Int cell)
    {
        if (!groundTilemap.HasTile(cell + Vector3Int.down)) return false;     // ground
        for (int i = 0; i < headroom; i++)
            if (groundTilemap.HasTile(cell + Vector3Int.up * i)) return false; // space
        return true;
    }

    private void CreateSpawnPoint(Vector3Int cell)
    {
        Vector3 worldPos = groundTilemap.GetCellCenterWorld(cell);
        SpawnPointTrigger sp = Instantiate(spawnPointPrefab, worldPos, Quaternion.identity, transform);

        CircleCollider2D circle = sp.GetComponent<CircleCollider2D>();
        circle.isTrigger = true;
        //circle.radius = triggerRadius;

        sp.spawner = this;
        sp.cell = cell;
        spawnPoints.Add(sp);
    }

    public void OnPlayerNearPoint(SpawnPointTrigger sp)
    {
        if (player == null) return;
        if (sp.currentEnemy != null) return;
        if (Time.time < nextSpawnTime) return;
        if (Time.time - sp.lastUsed < pointCooldown) return;

        CleanAliveList();
        if (aliveEnemies.Count >= maxEnemies) return;

        Vector2 spawnPosition = sp.transform.position;

        if (((Vector2)player.position - spawnPosition).sqrMagnitude < minRadius * minRadius) return;
        if (IsOnScreen(spawnPosition)) return;
        if (IsNearRecentDeath(spawnPosition)) return;
        if (!IsValidFloor(sp.cell)) return;

        GameObject enemy = SpawnEnemyAt(spawnPosition);
        if (enemy == null) return;

        sp.currentEnemy = enemy;
        sp.lastUsed = Time.time;
        nextSpawnTime = Time.time + spawnInterval;
    }
}
