using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Default Loadout")]
    [SerializeField] private BaseWeapon defaultRevolver;
    
    private BaseWeapon currentWeapon;

    public BaseWeapon CurrentWeapon => currentWeapon;
    /// <summary>Fired whenever the active weapon changes. Passes the newly equipped weapon.</summary>
    public event System.Action<BaseWeapon> OnWeaponChanged;

    private void Start()
    {
        if (currentWeapon != null)
            currentWeapon.gameObject.SetActive(false);

        if (defaultRevolver != null)
        {
            EquipWeapon(defaultRevolver);
        }
    }

    public void EquipWeapon(BaseWeapon newWeapon)
    {
        if (currentWeapon != null && currentWeapon != defaultRevolver)
        {
            currentWeapon.gameObject.SetActive(false);
        }
        else if (currentWeapon == defaultRevolver)
        {
            currentWeapon.gameObject.SetActive(false);
        }

        currentWeapon = newWeapon;
        OnWeaponChanged?.Invoke(currentWeapon);
        
        if (currentWeapon != null)
        {
            currentWeapon.gameObject.SetActive(true);
        }
    }

    public void DiscardCurrentWeapon()
    {
        if (currentWeapon != defaultRevolver && currentWeapon != null)
        {
            currentWeapon.gameObject.SetActive(false); // Can be replaced with actual drop logic (e.g. instantiating a pickup)
            
            EquipWeapon(defaultRevolver);
        }
    }
}
