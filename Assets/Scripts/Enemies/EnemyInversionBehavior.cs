using UnityEngine;

/// <summary>
/// Sits on every enemy prefab but starts DISABLED.
/// InversionManager enables it when inversion is active, turning the enemy
/// into a touchable weapon pickup that flees the player.
/// </summary>
[RequireComponent(typeof(EnemyAI))]
[RequireComponent(typeof(BaseEnemy))]
public class EnemyInversionBehavior : MonoBehaviour
{
    [Header("Visual Indicator")]
    [Tooltip("A child GameObject to activate while in inversion mode (e.g. a glowing orb or icon above the enemy).")]
    [SerializeField] private GameObject inversionIndicator;

    private EnemyAI enemyAI;
    private BaseEnemy baseEnemy;
    private bool hasBeenCollected = false;

    private void Awake()
    {
        enemyAI = GetComponent<EnemyAI>();
        baseEnemy = GetComponent<BaseEnemy>();
    }

    private void OnEnable()
    {
        hasBeenCollected = false;

        // Show visual indicator so players know this enemy dropped a weapon
        if (inversionIndicator != null)
            inversionIndicator.SetActive(true);

        // Disable the enemy's weapon while in flee mode so it can't shoot
        if (baseEnemy.equippedWeapon != null)
            baseEnemy.equippedWeapon.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        // Hide indicator and restore weapon when inversion ends without a pickup
        if (inversionIndicator != null)
            inversionIndicator.SetActive(false);

        if (!hasBeenCollected && baseEnemy.equippedWeapon != null)
            baseEnemy.equippedWeapon.gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasBeenCollected) return;
        if (!other.CompareTag("Player")) return;
        if (InversionManager.Instance == null || !InversionManager.Instance.IsInverted) return;

        hasBeenCollected = true;

        // The weapon stays active on the original enemy — WeaponManager will take ownership.
        // We intentionally do NOT re-enable it in OnDisable since the player now owns it.
        InversionManager.Instance.OnWeaponCollected(baseEnemy.equippedWeapon, enemyAI);
    }
}
