using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    private WeaponData weaponData;
    private Rigidbody rb;
    private Action<Projectile> releaseAction;
    private float lifeTimer;
    [SerializeField] private float maxLifeTime = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY;
    }

    public void InitPoolCallbacks(Action<Projectile> releaseAction)
    {
        this.releaseAction = releaseAction;
    }

    public void Initialize(WeaponData data, float speedMultiplier = 1f)
    {
        this.weaponData = data;
        this.lifeTimer = maxLifeTime;
        
        rb.linearVelocity = transform.forward * (weaponData.projectileSpeed * speedMultiplier);
    }

    private void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0)
        {
            Die();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Damage logic extension point
        // if (other.CompareTag("Enemy") { other.GetComponent<Enemy>().TakeDamage(weaponData.damage); }
        Die();
    }

    private void Die()
    {
        releaseAction?.Invoke(this);
    }
}
