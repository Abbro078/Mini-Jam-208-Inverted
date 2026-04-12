using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// World-space billboard health bar that floats above an enemy.
/// Place this on the same GameObject as BaseEnemy, or a child.
/// 
/// Required Canvas Hierarchy (child of this GameObject):
///   Canvas [World Space, sort order 1]
///     └── Background (Image, dark fill)
///         └── Fill (Slider)  ← assign to healthSlider
/// 
/// Canvas settings: Render Mode = World Space, Width = 1, Height = 0.1,
/// Scale = 0.01 on all axes so it reads cleanly above the enemy.
/// </summary>
[RequireComponent(typeof(BaseEnemy))]
public class EnemyHealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Canvas worldCanvas;
    [SerializeField] private Slider healthSlider;
    
    [Header("Positioning")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 2.2f, 0f);
    
    [Header("Behavior")]
    [Tooltip("Hide the bar when the enemy is at full health.")]
    [SerializeField] private bool hideWhenFull = true;

    private BaseEnemy baseEnemy;
    private Camera mainCamera;

    private void Awake()
    {
        baseEnemy = GetComponent<BaseEnemy>();
        mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        baseEnemy.OnHealthChanged += HandleHealthChanged;

        // Reset to full on respawn (pooled enemies)
        if (healthSlider != null) healthSlider.value = 1f;
        SetVisible(!hideWhenFull);
    }

    private void OnDisable()
    {
        baseEnemy.OnHealthChanged -= HandleHealthChanged;
    }

    private void LateUpdate()
    {
        if (worldCanvas == null || mainCamera == null) return;

        // Keep the bar above the enemy regardless of its rotation
        worldCanvas.transform.position = transform.position + offset;

        // Billboard: always face the camera (Y-axis only so it stays upright)
        Vector3 lookDir = worldCanvas.transform.position - mainCamera.transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
            worldCanvas.transform.rotation = Quaternion.LookRotation(lookDir);
    }

    private void HandleHealthChanged(float current, float max)
    {
        if (healthSlider == null) return;

        float normalized = max > 0f ? current / max : 0f;
        healthSlider.value = normalized;

        // Show bar as soon as the enemy takes any damage
        if (hideWhenFull)
            SetVisible(normalized < 1f);
    }

    private void SetVisible(bool visible)
    {
        if (worldCanvas != null)
            worldCanvas.gameObject.SetActive(visible);
    }
}
