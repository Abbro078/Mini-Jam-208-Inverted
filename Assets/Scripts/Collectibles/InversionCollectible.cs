using UnityEngine;

/// <summary>
/// Placed in the world by KillTracker when a kill threshold is reached.
/// On player contact, triggers InversionManager.ActivateInversion() and self-destructs.
/// </summary>
public class InversionCollectible : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private float bobHeight = 0.3f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float spinSpeed = 90f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // Bobbing up and down
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // Spinning
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (InversionManager.Instance != null)
            InversionManager.Instance.ActivateInversion();

        Destroy(gameObject);
    }
}
