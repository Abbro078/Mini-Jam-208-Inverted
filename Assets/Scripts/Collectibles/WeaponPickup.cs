using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [Header("Weapon Options (assign 3 non-default weapon prefabs)")]
    [Tooltip("The BaseWeapon prefabs the player can receive — one is chosen at random each time.")]
    public BaseWeapon[] weaponPrefabs = new BaseWeapon[3];

    [Header("Lifetime")]
    [Tooltip("Seconds before this pickup despawns if not collected.")]
    public float lifetime = 15f;

    [Header("Animation")]
    [SerializeField] private float bobHeight = 0.25f;
    [SerializeField] private float bobSpeed = 2.2f;
    [SerializeField] private float spinSpeed = 75f;

    private Vector3 startPosition;
    private BaseWeapon selectedWeapon;

    private void Start()
    {
        startPosition = transform.position;

        selectedWeapon = PickRandomWeapon();

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (selectedWeapon == null)
        {
            Debug.LogWarning("WeaponPickup: no valid weapon assigned — check weaponPrefabs array.");
            Destroy(gameObject);
            return;
        }

        WeaponManager wm = other.GetComponentInParent<WeaponManager>();
        if (wm == null) wm = FindFirstObjectByType<WeaponManager>();

        if (wm != null)
        {
            BaseWeapon instance = Instantiate(selectedWeapon, other.transform);
            instance.gameObject.SetActive(false); 
            wm.EquipWeapon(instance);
        }

        Destroy(gameObject);
    }

    private BaseWeapon PickRandomWeapon()
    {
        if (weaponPrefabs == null || weaponPrefabs.Length == 0) return null;

        System.Collections.Generic.List<BaseWeapon> valid = new();
        foreach (BaseWeapon wp in weaponPrefabs)
            if (wp != null) valid.Add(wp);

        if (valid.Count == 0) return null;

        return valid[Random.Range(0, valid.Count)];
    }
}
