using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Offset")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);

    [Header("Follow")]
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 currentVelocity;
    private bool isFollowing = true;

    private void Awake()
    {
        Instance = this;

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null || !isFollowing) return;

        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref currentVelocity,
            smoothTime
        );
    }

    public void StopFollowing() => isFollowing = false;
    public void ResumeFollowing() => isFollowing = true;

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}