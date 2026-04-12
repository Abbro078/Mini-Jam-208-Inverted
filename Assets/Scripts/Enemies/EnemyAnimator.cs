using UnityEngine;

/// <summary>
/// Drives the enemy Animator using state from EnemyAI and BaseWeapon.OnFired.
///
/// Required Animator Parameters:
///   float   "Speed"        — smoothed NavMeshAgent velocity. Idle fires when this reaches 0.
///   trigger "ShootTrigger" — pulsed ONLY when a projectile physically fires (respects fire rate).
///
/// Animator Controller Layout (Enemy):
///   Base Layer:
///     [Idle] ←→ [Run]   (Speed > 0.15 / Speed < 0.05)
///     [Any State] → [Shoot] (ShootTrigger) — uncheck "Can Transition To Self"
///     [Shoot] → exits via Has Exit Time back to Idle or Run
/// </summary>
[RequireComponent(typeof(EnemyAI))]
public class EnemyAnimator : MonoBehaviour
{
    private static readonly int SpeedHash        = Animator.StringToHash("Speed");
    private static readonly int ShootTriggerHash = Animator.StringToHash("ShootTrigger");

    [Tooltip("If no Animator component is on this GameObject, assign the one on the model child here.")]
    [SerializeField] private Animator animator;

    [Tooltip("How quickly the Speed parameter damps toward 0 when the agent stops. Larger = snappier.")]
    [SerializeField] private float speedDampTime = 0.1f;

    private EnemyAI enemyAI;
    private BaseEnemy baseEnemy;

    private void Awake()
    {
        enemyAI   = GetComponent<EnemyAI>();
        baseEnemy = GetComponent<BaseEnemy>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()  => SubscribeToWeapon();
    private void OnDisable() => UnsubscribeFromWeapon();

    private void SubscribeToWeapon()
    {
        if (baseEnemy?.equippedWeapon != null)
            baseEnemy.equippedWeapon.OnFired += HandleShot;
    }

    private void UnsubscribeFromWeapon()
    {
        if (baseEnemy?.equippedWeapon != null)
            baseEnemy.equippedWeapon.OnFired -= HandleShot;
    }

    /// <summary>
    /// Called only when the weapon actually fires (fire rate condition already passed inside TryShoot).
    /// This is the ONLY place ShootTrigger is set — distance/stance is intentionally ignored.
    /// </summary>
    private void HandleShot()
    {
        animator.SetTrigger(ShootTriggerHash);
    }

    private void Update()
    {
        if (animator == null) return;

        // Smooth the speed value so the agent's residual velocity after stopping
        // decays naturally to 0, letting the Idle transition fire correctly.
        animator.SetFloat(SpeedHash, enemyAI.Speed, speedDampTime, Time.deltaTime);
    }
}
