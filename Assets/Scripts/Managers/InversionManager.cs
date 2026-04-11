using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central singleton governing the inversion state.
/// Controls the CircleInvert shader's _Radius via Shader.SetGlobalFloat,
/// manages the active enemy list via WaveManager events,
/// and owns the inversion timer.
/// </summary>
public class InversionManager : MonoBehaviour
{
    public static InversionManager Instance { get; private set; }

    [Header("Shader")]
    [Tooltip("How long (seconds) the _Radius animates from 0 to 1 on activation.")]
    public float shaderAnimDuration = 0.8f;

    [Header("Inversion Timer")]
    [Tooltip("How many seconds enemies stay inverted before auto-reverting if no weapon is picked up.")]
    public float inversionDuration = 10f;

    // Read-only state flag used by KillTracker and others
    public bool IsInverted { get; private set; } = false;

    // Live registry of all enemies currently in the world, maintained via WaveManager events
    private readonly List<EnemyAI> liveEnemies = new List<EnemyAI>();

    private Coroutine shaderCoroutine;
    private Coroutine timerCoroutine;

    private static readonly int ShaderRadiusProperty = Shader.PropertyToID("_Radius");

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        WaveManager.OnEnemySpawned += RegisterEnemy;
        WaveManager.OnEnemyDespawned += UnregisterEnemy;
    }

    private void OnDisable()
    {
        WaveManager.OnEnemySpawned -= RegisterEnemy;
        WaveManager.OnEnemyDespawned -= UnregisterEnemy;
    }

    private void RegisterEnemy(EnemyAI ai)
    {
        if (!liveEnemies.Contains(ai))
            liveEnemies.Add(ai);

        // If inversion is already running when this enemy spawns mid-wave, immediately flip it
        if (IsInverted)
        {
            ai.SetFleeing(true);
            EnemyInversionBehavior inv = ai.GetComponent<EnemyInversionBehavior>();
            if (inv != null) inv.enabled = true;
        }
    }

    private void UnregisterEnemy(EnemyAI ai)
    {
        liveEnemies.Remove(ai);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Public API
    // ─────────────────────────────────────────────────────────────────────────

    public void ActivateInversion()
    {
        if (IsInverted) return;
        IsInverted = true;

        // Animate shader radius outward
        if (shaderCoroutine != null) StopCoroutine(shaderCoroutine);
        shaderCoroutine = StartCoroutine(AnimateRadius(0f, 1f, shaderAnimDuration));

        // Flip all live enemies into flee + pickup mode
        foreach (EnemyAI ai in liveEnemies)
        {
            ai.SetFleeing(true);
            EnemyInversionBehavior inv = ai.GetComponent<EnemyInversionBehavior>();
            if (inv != null) inv.enabled = true;
        }

        // Start the countdown timer
        if (timerCoroutine != null) StopCoroutine(timerCoroutine);
        timerCoroutine = StartCoroutine(InversionCountdown());
    }

    public void DeactivateInversion()
    {
        if (!IsInverted) return;
        IsInverted = false;

        // Stop the countdown if it's still running (e.g. weapon was collected)
        if (timerCoroutine != null) { StopCoroutine(timerCoroutine); timerCoroutine = null; }

        // Animate shader radius back inward
        if (shaderCoroutine != null) StopCoroutine(shaderCoroutine);
        shaderCoroutine = StartCoroutine(AnimateRadius(1f, 0f, shaderAnimDuration));

        // Restore all enemies to chase mode
        foreach (EnemyAI ai in liveEnemies)
        {
            ai.SetFleeing(false);
            EnemyInversionBehavior inv = ai.GetComponent<EnemyInversionBehavior>();
            if (inv != null) inv.enabled = false;
        }
    }

    /// <summary>Called by EnemyInversionBehavior when the player catches a fleeing enemy.</summary>
    public void OnWeaponCollected(BaseWeapon weapon, EnemyAI sourceEnemy)
    {
        // Give weapon to the player's WeaponManager
        WeaponManager wm = FindFirstObjectByType<WeaponManager>();
        if (wm != null && weapon != null)
            wm.EquipWeapon(weapon);

        // Restore that specific enemy immediately
        sourceEnemy.SetFleeing(false);
        EnemyInversionBehavior inv = sourceEnemy.GetComponent<EnemyInversionBehavior>();
        if (inv != null) inv.enabled = false;

        // End the inversion for everyone
        DeactivateInversion();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Coroutines
    // ─────────────────────────────────────────────────────────────────────────

    private IEnumerator AnimateRadius(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float radius = Mathf.Lerp(from, to, elapsed / duration);
            Shader.SetGlobalFloat(ShaderRadiusProperty, radius);
            yield return null;
        }
        Shader.SetGlobalFloat(ShaderRadiusProperty, to);
    }

    private IEnumerator InversionCountdown()
    {
        yield return new WaitForSeconds(inversionDuration);
        // Timer expired — revert without a weapon pickup
        DeactivateInversion();
    }
}
