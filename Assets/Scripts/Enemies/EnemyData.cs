using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemies/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Enemy Identity")]
    public string enemyName = "Basic Enemy";
    
    [Header("Stats")]
    public float maxHealth = 30f;
    public float moveSpeed = 3.5f;
    
    [Header("Combat AI")]
    [Tooltip("How close the enemy will get to the player before it stops moving to shoot.")]
    public float stoppingDistance = 5f;
}
