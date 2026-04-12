using UnityEngine;

/// <summary>
/// Attach to every enemy prefab.
/// Handles: damage taken and death sounds using 3D positional audio
/// (played via AudioManager.PlaySFX3D so the sound persists even as the enemy is pooled away).
///
/// Enemy shoot sounds are handled by WeaponSFX on the enemy's equipped weapon child GO.
/// </summary>
[RequireComponent(typeof(BaseEnemy))]
public class EnemySFX : MonoBehaviour
{
    [Header("Sounds")]
    [SerializeField] private AudioClip damagedClip;
    [SerializeField] private AudioClip deathClip;
    [Range(0f, 1f)] [SerializeField] private float damagedVolume = 0.85f;
    [Range(0f, 1f)] [SerializeField] private float deathVolume   = 1f;

    [Header("Damage Sound Cooldown")]
    [Tooltip("Prevents rapid damage events from spamming the hurt sound.")]
    [SerializeField] private float damageSoundCooldown = 0.1f;

    private BaseEnemy baseEnemy;
    private float lastDamageSoundTime = -999f;
    private float lastKnownHealth;

    private void Awake()
    {
        baseEnemy = GetComponent<BaseEnemy>();
    }

    private void OnEnable()
    {
        baseEnemy.OnHealthChanged += HandleHealthChanged;
        lastKnownHealth = baseEnemy.CurrentHealth;
    }

    private void OnDisable()
    {
        baseEnemy.OnHealthChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(float current, float max)
    {
        // Only react to damage, not healing
        if (current >= lastKnownHealth)
        {
            lastKnownHealth = current;
            return;
        }
        lastKnownHealth = current;

        Vector3 pos = transform.position;

        if (current <= 0f)
        {
            // Death — play 3D so it persists even after the GO is deactivated by the pool
            AudioManager.Instance?.PlaySFX3D(deathClip, pos, deathVolume);
        }
        else
        {
            // Hurt — apply cooldown to avoid spam on shotgun hits
            if (Time.time >= lastDamageSoundTime + damageSoundCooldown)
            {
                lastDamageSoundTime = Time.time;
                AudioManager.Instance?.PlaySFX3D(damagedClip, pos, damagedVolume);
            }
        }
    }
}
