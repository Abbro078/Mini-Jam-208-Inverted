using UnityEngine;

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

        if (inversionIndicator != null)
            inversionIndicator.SetActive(true);

        if (baseEnemy.equippedWeapon != null)
            baseEnemy.equippedWeapon.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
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
        
        InversionManager.Instance.OnWeaponCollected(baseEnemy.equippedWeapon, enemyAI);
    }
}
