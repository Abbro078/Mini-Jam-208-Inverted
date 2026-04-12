using System.Collections;
using UnityEngine;

/// <summary>
/// Attach to the Player GameObject.
/// Handles: footstep loop (coroutine, speed-scaled), damage taken, and death sounds.
///
/// Footsteps:
///   - Plays a random clip from footstepClips[] at an interval inversely proportional to speed.
///   - Interval automatically widens when the player slows and stops completely at idle.
/// </summary>
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerSFX : MonoBehaviour
{
    [Header("Footsteps")]
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float footstepIntervalFast = 0.28f;
    [SerializeField] private float footstepIntervalSlow = 0.55f;
    [Tooltip("Minimum XZ speed before footsteps play.")]
    [SerializeField] private float movementThreshold = 0.5f;
    [Range(0f, 1f)] [SerializeField] private float footstepVolume = 0.6f;

    [Header("Damage")]
    [SerializeField] private AudioClip damagedClip;
    [SerializeField] private AudioClip deathClip;
    [Range(0f, 1f)] [SerializeField] private float damagedVolume = 0.9f;

    private AudioSource audioSource;
    private Rigidbody rb;
    private PlayerHealth playerHealth;

    private float lastHealth;
    private bool isDead   = false;
    private Coroutine footstepCoroutine;

    private void Awake()
    {
        audioSource  = GetComponent<AudioSource>();
        audioSource.spatialBlend = 0f;   // Player sounds are 2D (camera-relative)
        audioSource.playOnAwake  = false;
        audioSource.loop         = false;

        rb           = GetComponent<Rigidbody>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += HandleHealthChanged;
            lastHealth = playerHealth.CurrentHealth;
        }

        footstepCoroutine = StartCoroutine(FootstepLoop());
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= HandleHealthChanged;

        if (footstepCoroutine != null)
        {
            StopCoroutine(footstepCoroutine);
            footstepCoroutine = null;
        }
    }

    // ─── Footsteps ────────────────────────────────────────────────────────────

    private IEnumerator FootstepLoop()
    {
        while (true)
        {
            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            float speed = horizontalVelocity.magnitude;

            if (speed >= movementThreshold && footstepClips.Length > 0)
            {
                // Pick a random footstep clip
                AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
                audioSource.PlayOneShot(clip, footstepVolume);

                // Interval: fast at high speed, slow at low speed
                float t = Mathf.InverseLerp(movementThreshold, 6f, speed);
                float interval = Mathf.Lerp(footstepIntervalSlow, footstepIntervalFast, t);
                yield return new WaitForSeconds(interval);
            }
            else
            {
                // Not moving — poll cheaply
                yield return new WaitForSeconds(0.05f);
            }
        }
    }

    // ─── Health ───────────────────────────────────────────────────────────────

    private void HandleHealthChanged(float current, float max)
    {
        if (isDead) return;

        if (current <= 0f)
        {
            isDead = true;
            Play(deathClip, 1f);
            return;
        }

        // Only play hurt sound when health decreases (not on heals)
        if (current < lastHealth)
            Play(damagedClip, damagedVolume);

        lastHealth = current;
    }

    private void Play(AudioClip clip, float volume)
    {
        if (clip == null || audioSource == null) return;
        audioSource.PlayOneShot(clip, volume);
    }
}
