using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    public float maxHealth = 100f;
    
    [Header("Unity Events (Inspector-wirable)")]
    public UnityEvent<float, float> OnHealthChangedEvent; // (currentHealth, maxHealth)
    public UnityEvent OnPlayerDied;

    /// <summary>C# event for code-only subscribers (e.g. PlayerHUD).</summary>
    public event Action<float, float> OnHealthChanged;

    private float currentHealth;

    // Public read-only accessors
    public float CurrentHealth => currentHealth;
    public float MaxHealth     => maxHealth;
    public float HealthNormalized => maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth = Mathf.Max(currentHealth - amount, 0f);
        
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnHealthChangedEvent?.Invoke(currentHealth, maxHealth);
        
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnHealthChangedEvent?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        OnPlayerDied?.Invoke();
        Debug.Log("Player has died.");
    }
}
