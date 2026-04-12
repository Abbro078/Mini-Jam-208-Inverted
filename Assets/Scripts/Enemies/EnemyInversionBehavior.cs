using UnityEngine;

[RequireComponent(typeof(EnemyAI))]
[RequireComponent(typeof(BaseEnemy))]
public class EnemyInversionBehavior : MonoBehaviour
{
    [Header("Weapon Reward")]
    [Tooltip("Which player weapon slot this enemy type grants when caught. Must match a weapon registered in WeaponManager.")]
    public WeaponSlot weaponRewardSlot = WeaponSlot.Shotgun;

    [Header("Visuals")]
    [Tooltip("The enemy's normal visual root — hidden while transformed.")]
    [SerializeField] private GameObject enemyVisualRoot;

    [Tooltip("A distinct collectible visual shown while fleeing (e.g. a glowing weapon model or orb).")]
    [SerializeField] private GameObject collectibleVisualRoot;

    [Header("Collectible Animation")]
    [SerializeField] private float bobHeight = 0.3f;
    [SerializeField] private float bobSpeed  = 2.5f;
    [SerializeField] private float spinSpeed = 80f;

    [Header("SFX")]
    [Tooltip("Sound played when the player catches this fleeing enemy.")]
    [SerializeField] private AudioClip weaponCatchClip;
    [Range(0f, 1f)] [SerializeField] private float catchVolume = 1f;

    private EnemyAI enemyAI;
    private BaseEnemy baseEnemy;
    private bool isTransformed = false;
    private float baseYPosition;

    private void Awake()
    {
        enemyAI  = GetComponent<EnemyAI>();
        baseEnemy = GetComponent<BaseEnemy>();
    }

    private void Update()
    {
        if (!isTransformed || collectibleVisualRoot == null) return;

        float newY = baseYPosition + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        collectibleVisualRoot.transform.localPosition = new Vector3(0f, newY, 0f);
        collectibleVisualRoot.transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);
    }
    
    public void EnterInversionMode()
    {
        if (isTransformed) return;
        isTransformed = true;

        baseYPosition = 0f; 

        if (enemyVisualRoot != null)     enemyVisualRoot.SetActive(false);
        if (collectibleVisualRoot != null) collectibleVisualRoot.SetActive(true);

        if (baseEnemy.equippedWeapon != null)
            baseEnemy.equippedWeapon.gameObject.SetActive(false);
    }

    public void ExitInversionMode()
    {
        if (!isTransformed) return;
        isTransformed = false;

        if (enemyVisualRoot != null)      enemyVisualRoot.SetActive(true);
        if (collectibleVisualRoot != null) collectibleVisualRoot.SetActive(false);

        if (baseEnemy.equippedWeapon != null)
            baseEnemy.equippedWeapon.gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isTransformed) return;
        if (!other.CompareTag("Player")) return;
        if (InversionManager.Instance == null || !InversionManager.Instance.IsInverted) return;

        AudioManager.Instance?.PlaySFX(weaponCatchClip, catchVolume);

        ExitInversionMode();
        InversionManager.Instance.OnEnemyCaught(weaponRewardSlot, baseEnemy);
    }
}
