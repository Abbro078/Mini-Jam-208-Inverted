using UnityEngine;

/// <summary>
/// Tracks total enemy kills. At each killThreshold milestone, spawns
/// an InversionCollectible at the position of the enemy that triggered the threshold.
/// </summary>
public class KillTracker : MonoBehaviour
{
    public static KillTracker Instance { get; private set; }

    [Header("Threshold Settings")]
    [Tooltip("How many kills between each Inversion Collectible spawn.")]
    public int killThreshold = 10;

    [Header("Prefab")]
    public GameObject inversionCollectiblePrefab;

    private int totalKills = 0;
    private int killsSinceLastSpawn = 0;

    // Tracks the last known death position so we can spawn the collectible there
    private Vector3 lastDeathPosition;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        BaseEnemy.OnEnemyDied += HandleEnemyKilled;
    }

    private void OnDisable()
    {
        BaseEnemy.OnEnemyDied -= HandleEnemyKilled;
    }

    private void HandleEnemyKilled(BaseEnemy enemy)
    {
        // Don't count kills that happen while inversion is already active
        if (InversionManager.Instance != null && InversionManager.Instance.IsInverted)
            return;

        lastDeathPosition = enemy.transform.position;
        totalKills++;
        killsSinceLastSpawn++;

        if (killsSinceLastSpawn >= killThreshold)
        {
            killsSinceLastSpawn = 0;
            SpawnCollectible();
        }
    }

    private void SpawnCollectible()
    {
        if (inversionCollectiblePrefab == null)
        {
            Debug.LogWarning("KillTracker: inversionCollectiblePrefab is not assigned!");
            return;
        }

        Instantiate(inversionCollectiblePrefab, lastDeathPosition, Quaternion.identity);
    }

    public int TotalKills => totalKills;
}
