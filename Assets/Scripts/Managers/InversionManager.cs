using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InversionManager : MonoBehaviour
{
    public static InversionManager Instance { get; private set; }

    [Header("Shader")]
    [Tooltip("How long (seconds) the _Radius animates from 0 to 1 on activation.")]
    public float shaderAnimDuration = 0.8f;

    [Header("Inversion Timer")]
    [Tooltip("How many seconds enemies stay inverted before auto-reverting if no weapon is picked up.")]
    public float inversionDuration = 10f;

    public bool IsInverted { get; private set; } = false;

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

    public void ActivateInversion()
    {
        if (IsInverted) return;
        IsInverted = true;

        if (shaderCoroutine != null) StopCoroutine(shaderCoroutine);
        shaderCoroutine = StartCoroutine(AnimateRadius(0f, 1f, shaderAnimDuration));

        foreach (EnemyAI ai in liveEnemies)
        {
            ai.SetFleeing(true);
            EnemyInversionBehavior inv = ai.GetComponent<EnemyInversionBehavior>();
            if (inv != null) inv.enabled = true;
        }

        if (timerCoroutine != null) StopCoroutine(timerCoroutine);
        timerCoroutine = StartCoroutine(InversionCountdown());
    }

    public void DeactivateInversion()
    {
        if (!IsInverted) return;
        IsInverted = false;

        if (timerCoroutine != null) { StopCoroutine(timerCoroutine); timerCoroutine = null; }

        if (shaderCoroutine != null) StopCoroutine(shaderCoroutine);
        shaderCoroutine = StartCoroutine(AnimateRadius(1f, 0f, shaderAnimDuration));

        foreach (EnemyAI ai in liveEnemies)
        {
            ai.SetFleeing(false);
            EnemyInversionBehavior inv = ai.GetComponent<EnemyInversionBehavior>();
            if (inv != null) inv.enabled = false;
        }
    }

    public void OnWeaponCollected(BaseWeapon weapon, EnemyAI sourceEnemy)
    {
        WeaponManager wm = FindFirstObjectByType<WeaponManager>();
        if (wm != null && weapon != null)
            wm.EquipWeapon(weapon);

        sourceEnemy.SetFleeing(false);
        EnemyInversionBehavior inv = sourceEnemy.GetComponent<EnemyInversionBehavior>();
        if (inv != null) inv.enabled = false;

        DeactivateInversion();
    }
    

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
