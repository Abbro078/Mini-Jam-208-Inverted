using System;
using UnityEngine;

public class BaseEnemy : MonoBehaviour, IDamageable
{
    [Header("Configuration")]
    public EnemyData stats;
    public BaseWeapon equippedWeapon;

    protected float currentHealth;
    
    public static event Action<BaseEnemy> OnEnemyDied;
    /// <summary>Fired on every hit with (currentHealth, maxHealth) values.</summary>
    public event Action<float, float> OnHealthChanged;

    public float CurrentHealth => currentHealth;
    public float MaxHealth     => stats != null ? stats.maxHealth : 1f;
    public float HealthNormalized => MaxHealth > 0f ? Mathf.Clamp01(currentHealth / MaxHealth) : 0f;

    protected virtual void OnEnable()
    {
        if (stats != null)
            currentHealth = stats.maxHealth;
    }

    public virtual void TakeDamage(float damageAmount)
    {
        currentHealth = Mathf.Max(currentHealth - damageAmount, 0f);
        OnHealthChanged?.Invoke(currentHealth, MaxHealth);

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
