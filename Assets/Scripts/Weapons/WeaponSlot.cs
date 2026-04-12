/// <summary>
/// Identifies each weapon type across the entire codebase.
/// Assign this on every BaseWeapon child of the player so WeaponManager can locate them.
/// </summary>
public enum WeaponSlot
{
    Revolver   = 0,
    Shotgun    = 1,
    Sniper     = 2,
    MachineGun = 3,
}
