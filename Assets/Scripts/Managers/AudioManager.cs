using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central singleton for SFX playback.
///
/// - PlaySFX(clip): Plays a non-positional (2D) clip — use for UI, pickups, player-at-camera sounds.
/// - PlaySFX3D(clip, position): Spawns a temporary AudioSource at the world position for 3D falloff.
///   The temporary source auto-destroys when the clip ends.
///
/// Attach to a persistent Manager GameObject in your scene (DontDestroyOnLoad optional).
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Volume")]
    [Range(0f, 1f)] public float masterSFXVolume = 1f;

    // Pool of 2D AudioSources for non-positional one-shots
    [Header("2D Source Pool")]
    [SerializeField] private int poolSize = 8;
    private List<AudioSource> sourcePool = new List<AudioSource>();
    private int poolIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        // Build the 2D pool
        for (int i = 0; i < poolSize; i++)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.spatialBlend = 0f; // Pure 2D
            src.playOnAwake  = false;
            sourcePool.Add(src);
        }
    }

    /// <summary>Play a 2D (non-positional) one-shot clip.</summary>
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null) return;

        // Round-robin through the pool
        AudioSource src = sourcePool[poolIndex];
        poolIndex = (poolIndex + 1) % sourcePool.Count;

        src.PlayOneShot(clip, masterSFXVolume * volumeScale);
    }

    /// <summary>
    /// Play a 3D positional one-shot clip at the given world position.
    /// Creates a temporary GameObject that destroys itself after the clip ends.
    /// </summary>
    public void PlaySFX3D(AudioClip clip, Vector3 position, float volumeScale = 1f,
                          float minDistance = 1f, float maxDistance = 25f)
    {
        if (clip == null) return;

        GameObject go = new GameObject($"SFX3D_{clip.name}");
        go.transform.position = position;

        AudioSource src = go.AddComponent<AudioSource>();
        src.clip         = clip;
        src.spatialBlend = 1f;              // Full 3D
        src.minDistance  = minDistance;
        src.maxDistance  = maxDistance;
        src.rolloffMode  = AudioRolloffMode.Linear;
        src.volume       = masterSFXVolume * volumeScale;
        src.Play();

        Destroy(go, clip.length + 0.05f);
    }
}
