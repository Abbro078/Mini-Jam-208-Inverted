using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Drives the player Animator using velocity from Rigidbody and weapon events.
///
/// Required Animator Parameters:
///   float   "Speed"        — XZ velocity magnitude for Idle/Run blend.
///   bool    "IsShooting"   — true while the shoot window is active (see shootHoldDuration).
///   int     "WeaponIndex"  — which weapon is equipped (see WeaponAnimIndex enum below).
///   trigger "ShootTrigger" — pulsed each shot, used to drive Shooting 1/2/etc. via sub-states.
///
/// Recommended Animator Controller Layout (Player):
///
///   BASE LAYER (lower body locomotion):
///     [Idle] → [Run]  (transition: Speed > 0.15)
///     [Run]  → [Idle] (transition: Speed < 0.15)
///
///   SHOOTING LAYER (upper body — use an Avatar Mask covering Spine upward):
///     [Empty] → [Shoot_Revolver]  (ShootTrigger, WeaponIndex == 0) → exits via Has Exit Time
///     [Empty] → [Shoot_Shotgun]   (ShootTrigger, WeaponIndex == 1) → exits via Has Exit Time
///     [Empty] → [Shoot_Sniper]    (ShootTrigger, WeaponIndex == 2) → exits via Has Exit Time
///     [Empty] → [Shoot_MachineGun](ShootTrigger, WeaponIndex == 3) → exits via Has Exit Time
///     Add future weapon states here following the same pattern.
///
/// Why Two Layers?
///   In isometric shooters the player moves and shoots simultaneously.
///   A dedicated upper-body layer lets locomotion and shooting blend cleanly
///   without creating a state-space explosion (IdleShoot, RunShoot, etc.).
/// </summary>
// [RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerAnimator : MonoBehaviour
{
    // ─── Animator Parameter Hashes ────────────────────────────────────────────
    private static readonly int SpeedHash        = Animator.StringToHash("Speed");
    private static readonly int IsShootingHash   = Animator.StringToHash("IsShooting");
    private static readonly int WeaponIndexHash  = Animator.StringToHash("WeaponIndex");
    private static readonly int ShootTriggerHash = Animator.StringToHash("ShootTrigger");

    /// <summary>
    /// Maps weapon types to their Animator integer index.
    /// Extend this if you add new weapons — ensure the Animator sub-states use matching values.
    /// </summary>
    public enum WeaponAnimIndex
    {
        Revolver   = 0,
        Shotgun    = 1,
        Sniper     = 2,
        MachineGun = 3,
    }

    [Header("Dependencies")]
    [SerializeField] private WeaponManager weaponManager;

    [Header("Shoot Hold Duration")]
    [Tooltip("How long IsShooting stays true after each shot. Match this to your Shoot animation length.")]
    [SerializeField] private float shootHoldDuration = 0.2f;

    [Header("Weapon Index Mapping")]
    [Tooltip("Map each equipped weapon prefab name to a WeaponAnimIndex. Uses ShotgunWeapon type, otherwise defaults.")]
    [SerializeField] private WeaponAnimIndex defaultWeaponIndex = WeaponAnimIndex.Revolver;

    [Header("Animator")]
    [SerializeField] private Animator animator;
    private Rigidbody rb;
    private BaseWeapon subscribedWeapon;
    private float shootTimer = 0f;

    private void Awake()
    {
        // animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        if (weaponManager == null)
            weaponManager = GetComponentInChildren<WeaponManager>();
    }

    private void OnEnable()
    {
        SubscribeToCurrentWeapon();
    }

    private void OnDisable()
    {
        UnsubscribeFromCurrentWeapon();
    }

    private void Update()
    {
        UpdateSpeed();
        UpdateShooting();
        UpdateWeaponIndex();
        SyncWeaponSubscription();
    }

    // ─── Speed ────────────────────────────────────────────────────────────────

    private void UpdateSpeed()
    {
        // Use only XZ plane to avoid vertical velocity affecting the blend
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        animator.SetFloat(SpeedHash, horizontalVelocity.magnitude);
    }

    // ─── Shooting ─────────────────────────────────────────────────────────────

    private void UpdateShooting()
    {
        if (shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
            animator.SetBool(IsShootingHash, true);
        }
        else
        {
            animator.SetBool(IsShootingHash, false);
        }
    }

    private void HandleShot()
    {
        animator.SetTrigger(ShootTriggerHash);
        shootTimer = shootHoldDuration;
    }

    // ─── Weapon Index ─────────────────────────────────────────────────────────

    private void UpdateWeaponIndex()
    {
        if (weaponManager == null) return;

        int index = ResolveWeaponIndex(weaponManager.CurrentWeapon);
        animator.SetInteger(WeaponIndexHash, index);
    }

    private int ResolveWeaponIndex(BaseWeapon weapon)
    {
        if (weapon == null) return (int)defaultWeaponIndex;

        // Identify by component type — ShotgunWeapon is the only subclass
        if (weapon is ShotgunWeapon)
            return (int)WeaponAnimIndex.Shotgun;

        // Identify by WeaponData name for the remaining base-class weapons
        if (weapon.weaponStats != null)
        {
            string name = weapon.weaponStats.name.ToLowerInvariant();
            if (name.Contains("sniper"))     return (int)WeaponAnimIndex.Sniper;
            if (name.Contains("machine"))    return (int)WeaponAnimIndex.MachineGun;
            if (name.Contains("revolver") || name.Contains("default")) return (int)WeaponAnimIndex.Revolver;
        }

        return (int)defaultWeaponIndex;
    }

    // ─── Weapon Subscription ──────────────────────────────────────────────────

    /// <summary>
    /// Called each frame to re-subscribe if the active weapon swaps (e.g. player picks up a new weapon).
    /// </summary>
    private void SyncWeaponSubscription()
    {
        if (weaponManager == null) return;

        BaseWeapon current = weaponManager.CurrentWeapon;
        if (current != subscribedWeapon)
        {
            UnsubscribeFromCurrentWeapon();
            subscribedWeapon = current;
            SubscribeToCurrentWeapon();
        }
    }

    private void SubscribeToCurrentWeapon()
    {
        if (weaponManager?.CurrentWeapon != null)
        {
            subscribedWeapon = weaponManager.CurrentWeapon;
            subscribedWeapon.OnFired += HandleShot;
        }
    }

    private void UnsubscribeFromCurrentWeapon()
    {
        if (subscribedWeapon != null)
        {
            subscribedWeapon.OnFired -= HandleShot;
            subscribedWeapon = null;
        }
    }
}
