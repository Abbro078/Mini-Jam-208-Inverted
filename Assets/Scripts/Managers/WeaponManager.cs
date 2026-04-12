using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages which of the player's pre-placed weapon children is currently active.
///
/// HOW TO SET UP IN EDITOR:
///   1. Add all 4 weapon GameObjects as children of this GameObject (or any player child).
///   2. On each BaseWeapon component, set its `weaponSlot` to the correct enum value.
///   3. No drag-and-drop references needed — WeaponManager scans its children at Awake.
///   4. All weapons start disabled; WeaponManager enables only the active one.
///
/// WHY NO INSTANTIATE:
///   Instantiating weapons breaks SkinnedMesh bone bindings because the bones live on
///   the original skeleton hierarchy. Toggling SetActive on pre-placed, pre-bound weapons
///   keeps all bindings intact.
/// </summary>
public class WeaponManager : MonoBehaviour
{
    [Header("Default Weapon")]
    [SerializeField] private WeaponSlot defaultSlot = WeaponSlot.Revolver;

    // Slot → pre-placed scene weapon; populated from children at Awake
    private readonly Dictionary<WeaponSlot, BaseWeapon> registeredWeapons = new();
    private BaseWeapon currentWeapon;

    public BaseWeapon CurrentWeapon => currentWeapon;

    /// <summary>Fired whenever the active weapon changes.</summary>
    public event System.Action<BaseWeapon> OnWeaponChanged;

    // ─── Init ──────────────────────────────────────────────────────────────────

    private void Awake()
    {
        // Scan all BaseWeapon components anywhere in the player hierarchy (including inactive GO)
        foreach (BaseWeapon w in GetComponentsInChildren<BaseWeapon>(includeInactive: true))
        {
            if (registeredWeapons.ContainsKey(w.weaponSlot))
            {
                Debug.LogWarning($"WeaponManager: DUPLICATE slot '{w.weaponSlot}' — '{w.name}' was skipped. " +
                                 $"Check that each weapon child has a unique WeaponSlot value set in the Inspector.");
                continue;
            }

            registeredWeapons[w.weaponSlot] = w;
            w.gameObject.SetActive(false); // All start disabled
            Debug.Log($"WeaponManager: registered '{w.name}' → slot {w.weaponSlot}");
        }

        if (registeredWeapons.Count == 0)
            Debug.LogError("WeaponManager: no weapons found in children! " +
                           "Add BaseWeapon components as children of this GameObject.");
    }

    private void Start()
    {
        EquipWeapon(defaultSlot);
    }

    // ─── Public API ────────────────────────────────────────────────────────────

    /// <summary>Equip a weapon by its slot identifier. No instantiation.</summary>
    public void EquipWeapon(WeaponSlot slot)
    {
        if (!registeredWeapons.TryGetValue(slot, out BaseWeapon target))
        {
            Debug.LogWarning($"WeaponManager: no weapon registered for slot {slot}.");
            return;
        }

        if (currentWeapon != null)
            currentWeapon.gameObject.SetActive(false);

        currentWeapon = target;
        currentWeapon.gameObject.SetActive(true);
        OnWeaponChanged?.Invoke(currentWeapon);
    }

    /// <summary>
    /// Equip by passing a BaseWeapon reference directly (convenience overload).
    /// Uses the weapon's own weaponSlot to look it up in the registry.
    /// </summary>
    public void EquipWeapon(BaseWeapon weapon)
    {
        if (weapon != null)
            EquipWeapon(weapon.weaponSlot);
    }

    /// <summary>Return to the default weapon (Revolver by default).</summary>
    public void DiscardCurrentWeapon()
    {
        EquipWeapon(defaultSlot);
    }

    /// <summary>Check whether a specific slot is registered (useful for UI graying out).</summary>
    public bool HasWeapon(WeaponSlot slot) => registeredWeapons.ContainsKey(slot);
}
