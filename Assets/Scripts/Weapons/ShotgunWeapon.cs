using UnityEngine;

public class ShotgunWeapon : BaseWeapon
{
    protected override void FireProjectile()
    {
        Transform origin = firePoint != null ? firePoint : transform;

        for (int i = 0; i < weaponStats.pelletCount; i++)
        {
            Projectile p = projectilePool.Get();
            
            float spreadYaw = Random.Range(-weaponStats.spreadAngle / 2f, weaponStats.spreadAngle / 2f);
            
            float spreadPitch = Random.Range(-weaponStats.spreadAngle / 6f, weaponStats.spreadAngle / 6f);
            
            Quaternion rotationOffset = Quaternion.Euler(spreadPitch, spreadYaw, 0f);
            
            float speedMult = Random.Range(1f - weaponStats.speedVariance, 1f + weaponStats.speedVariance);

            p.transform.SetPositionAndRotation(origin.position, origin.rotation * rotationOffset);
            p.Initialize(weaponStats, targetTag, speedMult);
        }
    }
}
