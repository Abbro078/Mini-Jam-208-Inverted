using UnityEngine;

/// <summary>
/// A world collectible that grants the player one of the configured weapon slots on pickup.
/// Uses WeaponManager.EquipWeapon(WeaponSlot) — no Instantiate, preserves SkinnedMesh bindings.
/// Despawns after a configurable lifetime if not collected.
/// </summary>
public class WeaponPickup : MonoBehaviour
{
    [Header("Weapon Slots (non-default options)")]
    [Tooltip("One slot is chosen at random on spawn. Must match a weapon registered in WeaponManager.")]
    public WeaponSlot[] weaponSlots = { WeaponSlot.Shotgun, WeaponSlot.Sniper, WeaponSlot.MachineGun };

    [Header("Lifetime")]
    [Tooltip("Seconds before this pickup despawns if not collected.")]
    public float lifetime = 15f;

    [Header("Animation")]
    [SerializeField] private float bobHeight = 0.25f;
    [SerializeField] private float bobSpeed  = 2.2f;
    [SerializeField] private float spinSpeed = 75f;

    private Vector3 startPosition;
    private WeaponSlot selectedSlot;
    private bool slotChosen = false;

    private void Start()
    {
        startPosition = transform.position;

        // Pick a random slot once and lock it for the lifetime of this pickup
        if (weaponSlots != null && weaponSlots.Length > 0)
        {
            selectedSlot = weaponSlots[Random.Range(0, weaponSlots.Length)];
            slotChosen = true;
        }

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

        if (!slotChosen)
        {
            Debug.LogWarning("WeaponPickup: no weapon slots configured.");
            Destroy(gameObject);
            return;
        }

        WeaponManager wm = other.GetComponentInParent<WeaponManager>();
        if (wm == null) wm = FindFirstObjectByType<WeaponManager>();

        wm?.EquipWeapon(selectedSlot); // Toggle SetActive only — no Instantiate

        Destroy(gameObject);
    }
}
