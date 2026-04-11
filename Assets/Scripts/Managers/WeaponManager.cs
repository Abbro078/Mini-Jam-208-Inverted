using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Default Loadout")]
    [SerializeField] private BaseWeapon defaultRevolver;
    
    private BaseWeapon currentWeapon;

    public BaseWeapon CurrentWeapon => currentWeapon;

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
            // In a complete game, we might unparent the weapon and enable its pickup collider here to drop it on the ground
        }
        else if (currentWeapon == defaultRevolver)
        {
            // Just disable the revolver as it functions as a permanent fallback
            currentWeapon.gameObject.SetActive(false);
        }

        currentWeapon = newWeapon;
        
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
