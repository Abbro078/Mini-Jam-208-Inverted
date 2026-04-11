using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class WaveManager : MonoBehaviour
{
    // Fired whenever an enemy is pulled from the pool and placed in the world
    public static event System.Action<EnemyAI> OnEnemySpawned;
    // Fired just before an enemy is returned to the pool (death or despawn)
    public static event System.Action<EnemyAI> OnEnemyDespawned;

    [Header("Wave Sequences")]
    public List<WaveData> waves;
    
    [Header("Environment Settings")]
    public Transform[] spawnPoints;
    
    [Tooltip("Minimum distance away from the player a spawn point must be to be selected.")]
    public float minSpawnDistance = 10f;

    private int currentWaveIndex = 0;
    private int enemiesSpawnedThisWave = 0;
    private int activeEnemiesAlive = 0;

    private Transform playerTransform;

    private Dictionary<int, IObjectPool<BaseEnemy>> enemyPools = new Dictionary<int, IObjectPool<BaseEnemy>>();
    
    private Dictionary<BaseEnemy, IObjectPool<BaseEnemy>> activeEnemiesToPools = new Dictionary<BaseEnemy, IObjectPool<BaseEnemy>>();

    private void Awake()
    {
        BaseEnemy.OnEnemyDied += HandleEnemyDeath;
    }

    private void OnDestroy()
    {
        BaseEnemy.OnEnemyDied -= HandleEnemyDeath;
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;

        if (waves.Count > 0)
        {
            StartCoroutine(StartWaveSequence(waves[currentWaveIndex]));
        }
    }

    private IEnumerator StartWaveSequence(WaveData wave)
    {
        enemiesSpawnedThisWave = 0;

        for (int i = 0; i < wave.initialBurstCount; i++)
        {
            if (enemiesSpawnedThisWave >= wave.totalEnemiesThisWave) break;
            SpawnRandomEnemyFromPool(wave);
        }

        while (enemiesSpawnedThisWave < wave.totalEnemiesThisWave)
        {
            yield return new WaitForSeconds(wave.spawnInterval);
            SpawnRandomEnemyFromPool(wave);
        }

        while (activeEnemiesAlive > 0)
        {
            yield return null;
        }

        currentWaveIndex++;
        if (currentWaveIndex < waves.Count)
        {
            StartCoroutine(StartWaveSequence(waves[currentWaveIndex]));
        }
        else
        {
            Debug.Log("All waves successfully completed! Player Wins.");
        }
    }

    private void SpawnRandomEnemyFromPool(WaveData wave)
    {
        if (wave.allowedEnemies.Count == 0) return;

        // Calculate Random Weighted Enemy Type
        int totalWeight = 0;
        foreach (var pool in wave.allowedEnemies) totalWeight += pool.weight;
        
        int randomValue = Random.Range(0, totalWeight);
        BaseEnemy selectedPrefab = null;

        foreach (var pool in wave.allowedEnemies)
        {
            if (randomValue < pool.weight)
            {
                selectedPrefab = pool.enemyPrefab;
                break;
            }
            randomValue -= pool.weight;
        }

        if (selectedPrefab == null) return;

        // Pick Valid Spawn Point far from player
        Transform spawnPoint = GetValidSpawnPoint();
        if (spawnPoint == null) return; 

        // Get or Create Object Pool for this specific Prefab
        int prefabId = selectedPrefab.gameObject.GetInstanceID();
        if (!enemyPools.ContainsKey(prefabId))
        {
            InitializePoolForPrefab(selectedPrefab, prefabId);
        }

        // Withdraw from pool — note: actionOnGet does NOT activate the object yet
        BaseEnemy enemy = enemyPools[prefabId].Get();

        // Position and warp BEFORE activating so the NavMeshAgent doesn't fight us
        enemy.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        UnityEngine.AI.NavMeshAgent agent = enemy.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null)
            agent.Warp(spawnPoint.position);
        
        enemy.gameObject.SetActive(true);

        // Notify InversionManager (and any other listeners) that a new enemy is live
        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        if (ai != null) OnEnemySpawned?.Invoke(ai);

        // Track for clean releases later
        activeEnemiesToPools[enemy] = enemyPools[prefabId];
        
        enemiesSpawnedThisWave++;
        activeEnemiesAlive++;
    }

    private Transform GetValidSpawnPoint()
    {
        if (spawnPoints.Length == 0) return null;

        // Compile a list of valid spawn points that are distant enough from the player
        List<Transform> validPoints = new List<Transform>();
        
        foreach(Transform point in spawnPoints)
        {
            if (playerTransform == null || Vector3.Distance(point.position, playerTransform.position) >= minSpawnDistance)
            {
                validPoints.Add(point);
            }
        }

        if (validPoints.Count > 0)
        {
            return validPoints[Random.Range(0, validPoints.Count)];
        }
        
        // Failsafe: Just pick the furthest one overall if all 20 points are technically too close
        Transform furthest = spawnPoints[0];
        float maxDist = -1f;
        foreach(Transform point in spawnPoints)
        {
            float distance = playerTransform != null ? Vector3.Distance(point.position, playerTransform.position) : 0;
            if (distance > maxDist)
            {
                maxDist = distance;
                furthest = point;
            }
        }
        return furthest;
    }

    private void InitializePoolForPrefab(BaseEnemy prefab, int prefabId)
    {
        IObjectPool<BaseEnemy> newPool = new ObjectPool<BaseEnemy>(
            createFunc: () =>
            {
                BaseEnemy instance = Instantiate(prefab);
                instance.gameObject.SetActive(false); // Start inactive so we can position before enabling
                return instance;
            },
            actionOnGet: (obj) => { /* SetActive is handled manually in SpawnRandomEnemyFromPool */ },
            actionOnRelease: (obj) => obj.gameObject.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj.gameObject),
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: 150
        );

        enemyPools[prefabId] = newPool;
    }

    private void HandleEnemyDeath(BaseEnemy enemy)
    {
        activeEnemiesAlive--;

        // Notify listeners before releasing so they can clean up their references
        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        if (ai != null) OnEnemyDespawned?.Invoke(ai);
        
        if (activeEnemiesToPools.ContainsKey(enemy))
        {
            activeEnemiesToPools[enemy].Release(enemy);
            activeEnemiesToPools.Remove(enemy);
        }
        else
        {
            enemy.gameObject.SetActive(false); 
        }
    }
}
