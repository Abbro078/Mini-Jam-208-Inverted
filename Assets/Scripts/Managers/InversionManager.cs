using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InversionManager : MonoBehaviour
{
    public static InversionManager Instance { get; private set; }

    [Header("Shader")]
    [Tooltip("Seconds for _Radius to animate from 0→1 on activation (and 1→0 on deactivation).")]
    public float shaderAnimDuration = 0.8f;

    [Header("Inversion Timer")]
    [Tooltip("How long enemies stay transformed. Catching one ends this early for everyone.")]
    public float inversionDuration = 12f;

    public bool IsInverted { get; private set; } = false;

    private readonly List<EnemyAI> liveEnemies = new List<EnemyAI>();

    private Coroutine shaderCoroutine;
    private Coroutine timerCoroutine;

    private static readonly int ShaderRadiusID = Shader.PropertyToID("_Radius");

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
            TransformEnemy(ai);
    }

    private void UnregisterEnemy(EnemyAI ai)
    {
        liveEnemies.Remove(ai);
    }
    
    public void ActivateInversion()
    {
        if (IsInverted) return;
        IsInverted = true;

        InvertCircleController.Instance.TriggerInvert(); 

        foreach (EnemyAI ai in liveEnemies)
            TransformEnemy(ai);

        if (timerCoroutine != null) StopCoroutine(timerCoroutine);
        timerCoroutine = StartCoroutine(InversionCountdown());
    }
    
    public void OnEnemyCaught(BaseWeapon weaponRewardPrefab, BaseEnemy baseEnemy)
    {
        if (weaponRewardPrefab != null)
        {
            WeaponManager wm = FindFirstObjectByType<WeaponManager>();
            if (wm != null)
            {
                BaseWeapon instance = Instantiate(weaponRewardPrefab, wm.transform);
                instance.gameObject.SetActive(false); 
                wm.EquipWeapon(instance);
            }
        }

        DeactivateInversion();
        baseEnemy.InvokeDie();
    }

    public void DeactivateInversion()
    {
        if (!IsInverted) return;
        IsInverted = false;

        if (timerCoroutine != null) { StopCoroutine(timerCoroutine); timerCoroutine = null; }

        InvertCircleController.Instance.RemoveInvert();

        foreach (EnemyAI ai in liveEnemies)
            RevertEnemy(ai);
    }
    
    private void TransformEnemy(EnemyAI ai)
    {
        ai.SetFleeing(true);

        EnemyInversionBehavior inv = ai.GetComponent<EnemyInversionBehavior>();
        if (inv != null) inv.EnterInversionMode();
    }

    private void RevertEnemy(EnemyAI ai)
    {
        ai.SetFleeing(false);

        EnemyInversionBehavior inv = ai.GetComponent<EnemyInversionBehavior>();
        if (inv != null) inv.ExitInversionMode();
    }
    
    private IEnumerator AnimateRadius(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            Shader.SetGlobalFloat(ShaderRadiusID, Mathf.Lerp(from, to, elapsed / duration));
            elapsed += Time.deltaTime;
            yield return null;
        }
        Shader.SetGlobalFloat(ShaderRadiusID, to);
    }

    private IEnumerator InversionCountdown()
    {
        yield return new WaitForSeconds(inversionDuration);
        DeactivateInversion();
    }
}
