using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Weapons/WeaponData")]
public class WeaponData : ScriptableObject
{
    [Header("Base Stats")]
    public float damage = 10f;
    public float projectileSpeed = 20f;
    public float fireRate = 0.2f;
    public int maxAmmo = 6;
    public float reloadTime = 1.5f;
    
    [Header("Visuals")]
    public GameObject projectilePrefab;
    [Tooltip("Displayed as the active weapon icon in the HUD.")]
    public Sprite weaponIcon;
    
    [Header("Shotgun Specifics")]
    public int pelletCount = 1;
    [Range(0f, 90f)]
    public float spreadAngle = 0f;
    [Tooltip("Randomness multiplier for shotgun pellet speed. 0 means all bullets travel at the same velocity.")]
    [Range(0f, 1f)]
    public float speedVariance = 0.3f; 
}
