using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Configuration")]
    public float moveSpeed = 8f;
    
    [Header("Input Bindings")]
    [SerializeField] private InputActionReference moveAction;

    private Rigidbody rb;
    private Vector2 moveInput;
    private Camera mainCamera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation; 
        mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        if (moveAction != null)
            moveAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.action.Disable();
    }

    private void Update()
    {
        if (moveAction != null)
        {
            moveInput = moveAction.action.ReadValue<Vector2>();
        }
    }

    private void FixedUpdate()
    {
        if (mainCamera == null) return;

        Vector3 camForward = mainCamera.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = mainCamera.transform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 moveVelocity = camForward * moveInput.y + camRight * moveInput.x;
        
        if (moveVelocity.sqrMagnitude > 1f)
            moveVelocity.Normalize();

        rb.linearVelocity = moveVelocity * moveSpeed;
    }
}
