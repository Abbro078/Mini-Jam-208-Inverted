using UnityEngine;
using UnityEngine.Pool;
using System.Collections;

public class BaseWeapon : MonoBehaviour
{
    [Header("Configuration")]
    public WeaponData weaponStats;
    public Transform firePoint;
    
    [Header("AI & Target Settings")]
    public string targetTag = "Enemy";
    public bool infiniteAmmo = false;

    /// <summary>Fired every time this weapon successfully discharges a projectile.</summary>
    public event System.Action OnFired;

    protected int currentAmmo;
    protected bool isReloading;
    protected float nextFireTime;
    protected float reloadProgress; // 0=start, 1=complete

    public int CurrentAmmo      => currentAmmo;
    public int MaxAmmo          => weaponStats != null ? weaponStats.maxAmmo : 0;
    public bool IsReloading     => isReloading;
    public float ReloadProgress => reloadProgress;

    protected IObjectPool<Projectile> projectilePool;

    protected virtual void Start()
    {
        currentAmmo = weaponStats.maxAmmo;
        
        projectilePool = new ObjectPool<Projectile>(
            CreateProjectile,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyProjectile,
            collectionCheck: false,
            defaultCapacity: 20,
            maxSize: 200
        );
    }

    private Projectile CreateProjectile()
    {
        if (weaponStats.projectilePrefab == null)
        {
            Debug.LogError($"WeaponData {weaponStats.name} is missing a Projectile Prefab!");
            return null;
        }

        GameObject obj = Instantiate(weaponStats.projectilePrefab);
        Projectile p = obj.GetComponent<Projectile>();
        if (p == null) p = obj.AddComponent<Projectile>();
        
        p.InitPoolCallbacks(ReleaseProjectile);
        return p;
    }

    private void OnTakeFromPool(Projectile p) => p.gameObject.SetActive(true);
    private void OnReturnedToPool(Projectile p) => p.gameObject.SetActive(false);
    private void OnDestroyProjectile(Projectile p) => Destroy(p.gameObject);

    private void ReleaseProjectile(Projectile p)
    {
        projectilePool.Release(p);
    }

    public virtual bool TryShoot()
    {
        if (isReloading || Time.time < nextFireTime) return false;

        if (!infiniteAmmo && currentAmmo <= 0)
        {
            StartCoroutine(ReloadRoutine());
            return false;
        }

        FireProjectile();
        OnFired?.Invoke();
        
        if (!infiniteAmmo)
            currentAmmo--;
            
        nextFireTime = Time.time + weaponStats.fireRate;
        return true;
    }

    protected virtual void FireProjectile()
    {
        Projectile p = projectilePool.Get();
        
        Transform origin = firePoint != null ? firePoint : transform;
        p.transform.SetPositionAndRotation(origin.position, origin.rotation);
        p.Initialize(weaponStats, targetTag);
    }

    public virtual void RequestReload()
    {
        if (!isReloading && currentAmmo < weaponStats.maxAmmo)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    protected virtual IEnumerator ReloadRoutine()
    {
        isReloading = true;
        reloadProgress = 0f;

        float elapsed = 0f;
        while (elapsed < weaponStats.reloadTime)
        {
            elapsed += Time.deltaTime;
            reloadProgress = Mathf.Clamp01(elapsed / weaponStats.reloadTime);
            yield return null;
        }

        currentAmmo = weaponStats.maxAmmo;
        reloadProgress = 0f;
        isReloading = false;
    }
}
