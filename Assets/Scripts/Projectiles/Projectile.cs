using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    private WeaponData weaponData;
    private Rigidbody rb;
    private Action<Projectile> releaseAction;
    private string targetTag;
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

    public void Initialize(WeaponData data, string targetTag, float speedMultiplier = 1f)
    {
        this.weaponData = data;
        this.targetTag = targetTag;
        this.lifeTimer = maxLifeTime;

        // Assign the bullet to the correct physics layer so the Layer Collision Matrix
        // handles which objects it can physically hit — no tag-checking needed for filtering.
        gameObject.layer = LayerMask.NameToLayer(
            targetTag == "Player" ? "EnemyBullet" : "PlayerBullet"
        );
        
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
        // Try to deal damage via the IDamageable interface.
        // If the collider doesn't implement it (e.g. a wall), we still destroy the bullet
        // but we DON'T call TakeDamage on random geometry.
        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(weaponData.damage);
        }

        // Always die on any physical contact (target or wall).
        // The Layer Collision Matrix already guarantees we only receive events
        // from valid collision partners, so we never hit the wrong thing.
        Die();
    }

    private void Die()
    {
        releaseAction?.Invoke(this);
    }
}

