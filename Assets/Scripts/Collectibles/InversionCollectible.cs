using UnityEngine;

public class InversionCollectible : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private float bobHeight = 0.3f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float spinSpeed = 90f;

    [Header("SFX")]
    [SerializeField] private AudioClip pickupClip;
    [Range(0f, 1f)] [SerializeField] private float pickupVolume = 1f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        AudioManager.Instance?.PlaySFX(pickupClip, pickupVolume);

        if (InversionManager.Instance != null)
            InversionManager.Instance.ActivateInversion();

        Destroy(gameObject);
    }
}
