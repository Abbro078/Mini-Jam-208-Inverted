using UnityEngine;

/// <summary>
/// Drives the enemy Animator using state read from EnemyAI and BaseWeapon.OnFired.
///
/// Required Animator Parameters:
///   float  "Speed"      — set every frame from NavMeshAgent velocity.
///   bool   "IsShooting" — true while the enemy is in attack stance.
///   trigger "ShootTrigger" — pulsed each time a projectile fires.
///
/// Animator Controller Layout (Enemy):
///   Base Layer:
///     [Idle]  ←→  [Run]   (transition on: Speed > 0.15)
///     [Any State] → [Shoot] (on ShootTrigger)
///     [Shoot] → exits to [Run] or [Idle] via Has Exit Time
///
///   Tips:
///     - Uncheck "Can Transition To Self" on [Any State] → [Shoot].
///     - If Run and Shoot must blend, put them on separate layers with an Avatar Mask.
/// </summary>
[RequireComponent(typeof(EnemyAI))]
public class EnemyAnimator : MonoBehaviour
{
    
    private static readonly int SpeedHash       = Animator.StringToHash("Speed");
    private static readonly int IsShootingHash  = Animator.StringToHash("IsShooting");
    private static readonly int ShootTriggerHash = Animator.StringToHash("ShootTrigger");

    [SerializeField] private Animator animator;
    
    private EnemyAI enemyAI;
    private BaseEnemy baseEnemy;

    private void Awake()
    {
        enemyAI   = GetComponent<EnemyAI>();
        baseEnemy = GetComponent<BaseEnemy>();
    }

    private void OnEnable()
    {
        SubscribeToWeapon();
    }

    private void OnDisable()
    {
        UnsubscribeFromWeapon();
    }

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

    private void HandleShot()
    {
        animator.SetTrigger(ShootTriggerHash);
    }

    private void Update()
    {
        animator.SetFloat(SpeedHash, enemyAI.Speed);
        animator.SetBool(IsShootingHash, enemyAI.IsInAttackStance);
    }
}
