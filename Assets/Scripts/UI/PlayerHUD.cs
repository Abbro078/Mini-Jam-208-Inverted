using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Master HUD controller. Drives:
///   - Player health bar (bottom-left corner)
///   - Ammo counter text + reload progress slider
///   - Active weapon icon
///   - Inversion progress bar (fill toward kill threshold)
/// 
/// Required Canvas Hierarchy (Screen Space - Overlay):
///   HUDCanvas
///     ├── PlayerHealthPanel
///     │     ├── HealthBarBG (Image)
///     │     └── HealthSlider (Slider)          ← playerHealthSlider
///     ├── WeaponPanel
///     │     ├── WeaponIcon (Image)              ← weaponIcon
///     │     ├── AmmoText (TMP_Text)             ← ammoText   e.g. "6 / 6"
///     │     └── ReloadSliderGroup
///     │           └── ReloadSlider (Slider)     ← reloadSlider
///     └── InversionPanel
///           ├── InversionBar (Slider)           ← inversionProgress
///           └── InversionLabel (TMP_Text)       ← inversionLabel  e.g. "Power Bar"
/// </summary>
public class PlayerHUD : MonoBehaviour
{
    [Header("Player Health")]
    [SerializeField] private Slider playerHealthSlider;

    [Header("Weapon HUD")]
    [SerializeField] private Image    weaponIcon;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private Slider   reloadSlider;
    [SerializeField] private GameObject reloadGroup; // Parent to show/hide the reload slider row

    [Header("Inversion Progress")]
    [SerializeField] private Slider   inversionProgress;
    [SerializeField] private TMP_Text inversionLabel;
    [Tooltip("GameObject containing the popup. Managed by MapSearchPopup separately.")]
    [SerializeField] private MapSearchPopup searchPopup;

    private PlayerHealth playerHealth;
    private WeaponManager weaponManager;
    private KillTracker killTracker;

    // ─── Init ──────────────────────────────────────────────────────────────────

    private void Start()
    {
        playerHealth  = FindFirstObjectByType<PlayerHealth>();
        weaponManager = FindFirstObjectByType<WeaponManager>();
        killTracker   = KillTracker.Instance;

        if (playerHealth != null)
            playerHealth.OnHealthChanged += HandlePlayerHealthChanged;

        if (weaponManager != null)
            weaponManager.OnWeaponChanged += HandleWeaponChanged;

        if (killTracker != null)
            killTracker.OnThresholdReached += HandleThresholdReached;

        // Initialise UI immediately
        if (playerHealth != null)
            HandlePlayerHealthChanged(playerHealth.CurrentHealth, playerHealth.MaxHealth);

        if (weaponManager?.CurrentWeapon != null)
            HandleWeaponChanged(weaponManager.CurrentWeapon);
    }

    private void OnDestroy()
    {
        if (playerHealth != null)  playerHealth.OnHealthChanged -= HandlePlayerHealthChanged;
        if (weaponManager != null) weaponManager.OnWeaponChanged -= HandleWeaponChanged;
        if (killTracker != null)   killTracker.OnThresholdReached -= HandleThresholdReached;
    }

    // ─── Per-Frame Updates ─────────────────────────────────────────────────────

    private void Update()
    {
        UpdateAmmoHUD();
        UpdateInversionBar();
    }

    // ─── Player Health ─────────────────────────────────────────────────────────

    private void HandlePlayerHealthChanged(float current, float max)
    {
        if (playerHealthSlider == null) return;
        playerHealthSlider.value = max > 0f ? current / max : 0f;
    }

    // ─── Weapon HUD ────────────────────────────────────────────────────────────

    private void HandleWeaponChanged(BaseWeapon weapon)
    {
        if (weapon == null) return;

        // Icon
        if (weaponIcon != null && weapon.weaponStats?.weaponIcon != null)
        {
            weaponIcon.sprite = weapon.weaponStats.weaponIcon;
            weaponIcon.enabled = true;
        }
    }

    private void UpdateAmmoHUD()
    {
        BaseWeapon weapon = weaponManager?.CurrentWeapon;
        if (weapon == null) return;

        // Ammo counter
        if (ammoText != null)
        {
            if (weapon.infiniteAmmo)
                ammoText.text = "∞";
            else
                ammoText.text = $"{weapon.CurrentAmmo} / {weapon.MaxAmmo}";
        }

        // Reload slider — show only while reloading
        bool isReloading = weapon.IsReloading;
        if (reloadGroup != null) reloadGroup.SetActive(isReloading);
        if (reloadSlider != null && isReloading)
            reloadSlider.value = weapon.ReloadProgress;
    }

    // ─── Inversion Progress ────────────────────────────────────────────────────

    private void UpdateInversionBar()
    {
        if (inversionProgress == null || killTracker == null) return;
        inversionProgress.value = killTracker.KillProgress;

        if (inversionLabel != null)
            inversionLabel.text = $"{killTracker.KillsRemaining} kills";
    }

    private void HandleThresholdReached()
    {
        // Snap bar to full briefly before it resets via KillProgress on the next frame
        if (inversionProgress != null) inversionProgress.value = 1f;

        if (searchPopup != null) searchPopup.Show();
    }
}
