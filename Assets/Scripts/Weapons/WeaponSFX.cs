using UnityEngine;

/// <summary>
/// Attach to every weapon GameObject (player and enemy alike).
/// Each weapon prefab gets its own distinct clips — configure per-prefab in the Inspector.
///
/// Handles: shoot, reload start, reload complete, and empty-click sounds.
/// Uses a local 3D AudioSource so shots sound positional in the world.
///
/// Weapon-to-clip assignment:
///   Revolver    — short punchy crack
///   Shotgun     — heavy boom
///   Sniper      — sharp high-velocity crack
///   Machine Gun — rapid light burst (low-pitched)
///   Enemy types — configure on their weapon child GO
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class WeaponSFX : MonoBehaviour
{
    [Header("Shoot")]
    [SerializeField] private AudioClip shootClip;
    [Range(0f, 1f)] [SerializeField] private float shootVolume = 1f;

    [Header("Reload")]
    [SerializeField] private AudioClip reloadStartClip;
    [SerializeField] private AudioClip reloadCompleteClip;
    [Range(0f, 1f)] [SerializeField] private float reloadVolume = 0.8f;

    [Header("Empty Click")]
    [SerializeField] private AudioClip emptyClickClip;
    [Range(0f, 1f)] [SerializeField] private float emptyClickVolume = 0.6f;

    private AudioSource audioSource;
    private BaseWeapon weapon;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 1f;   // 3D
        audioSource.playOnAwake  = false;
        audioSource.loop         = false;

        weapon = GetComponent<BaseWeapon>();
        if (weapon == null) weapon = GetComponentInParent<BaseWeapon>();
    }

    private void OnEnable()
    {
        if (weapon == null) return;
        weapon.OnFired           += HandleFired;
        weapon.OnReloadStarted   += HandleReloadStarted;
        weapon.OnReloadCompleted += HandleReloadCompleted;
        weapon.OnTriedFireEmpty  += HandleEmptyClick;
    }

    private void OnDisable()
    {
        if (weapon == null) return;
        weapon.OnFired           -= HandleFired;
        weapon.OnReloadStarted   -= HandleReloadStarted;
        weapon.OnReloadCompleted -= HandleReloadCompleted;
        weapon.OnTriedFireEmpty  -= HandleEmptyClick;
    }

    private void HandleFired()          => Play(shootClip, shootVolume);
    private void HandleReloadStarted()  => Play(reloadStartClip, reloadVolume);
    private void HandleReloadCompleted()=> Play(reloadCompleteClip, reloadVolume);
    private void HandleEmptyClick()     => Play(emptyClickClip, emptyClickVolume);

    private void Play(AudioClip clip, float volume)
    {
        if (clip == null || audioSource == null) return;
        audioSource.PlayOneShot(clip, volume);
    }
}
