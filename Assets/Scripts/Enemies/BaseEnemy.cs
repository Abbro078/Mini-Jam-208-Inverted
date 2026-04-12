using System;
using UnityEngine;

public class BaseEnemy : MonoBehaviour, IDamageable
{
    [Header("Configuration")]
    public EnemyData stats;
    public BaseWeapon equippedWeapon;

    protected float currentHealth;
    
    public static event Action<BaseEnemy> OnEnemyDied;

    protected virtual void OnEnable()
    {
        if (stats != null)
            currentHealth = stats.maxHealth;
    }

    public virtual void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        OnEnemyDied?.Invoke(this);
        if (!gameObject.scene.isSubScene) 
        {
            // Optional fallback
        }
    }

    public void InvokeDie()
    {
        Die();
    }
}
