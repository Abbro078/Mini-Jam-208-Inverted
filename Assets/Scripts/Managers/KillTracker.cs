using UnityEngine;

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

    /// <summary>0‒1 fraction toward the next inversion collectible.</summary>
    public float KillProgress => killThreshold > 0 ? Mathf.Clamp01((float)killsSinceLastSpawn / killThreshold) : 0f;
    public int KillsRemaining => Mathf.Max(killThreshold - killsSinceLastSpawn, 0);

    /// <summary>Fired the moment the threshold is reached and the collectible is spawned.</summary>
    public event System.Action OnThresholdReached;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()  => BaseEnemy.OnEnemyDied += HandleEnemyKilled;
    private void OnDisable() => BaseEnemy.OnEnemyDied -= HandleEnemyKilled;

    private void HandleEnemyKilled(BaseEnemy enemy)
    {
        if (InversionManager.Instance != null && InversionManager.Instance.IsInverted)
            return;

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

        WaveManager wm = FindFirstObjectByType<WaveManager>();
        Transform spawnPoint = wm != null ? wm.GetValidSpawnPoint() : null;

        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : Vector3.zero;

        Instantiate(inversionCollectiblePrefab, spawnPos, Quaternion.identity);

        // Notify the HUD to show the 'search the map' popup
        OnThresholdReached?.Invoke();
    }

    public int TotalKills => totalKills;
}
