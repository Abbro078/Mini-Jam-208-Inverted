using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemySpawnPool
{
    public BaseEnemy enemyPrefab;
    
    [Tooltip("Higher weight = more likely to be picked relative to others in the pool.")]
    public int weight = 1; 
}

[CreateAssetMenu(fileName = "NewWaveData", menuName = "Spawning/WaveData")]
public class WaveData : ScriptableObject
{
    [Header("Wave Volume")]
    public int totalEnemiesThisWave = 20;
    
    [Tooltip("The initial burst of enemies spawned instantly when the wave starts.")]
    public int initialBurstCount = 5; 
    
    [Tooltip("The time delay between subsequent enemy spawns after the burst.")]
    public float spawnInterval = 1.5f;   

    [Header("Enemy Pool")]
    public List<EnemySpawnPool> allowedEnemies; 
}
