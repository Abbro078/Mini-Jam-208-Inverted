using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAiming : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private Camera mainCamera;
    
    [Header("Input Bindings")]
    [SerializeField] private InputActionReference aimAction;
    
    private Plane groundPlane; 

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        groundPlane = new Plane(Vector3.up, new Vector3(0, transform.position.y, 0)); 
    }

    private void OnEnable()
    {
        if (aimAction != null)
            aimAction.action.Enable();
    }

    private void OnDisable()
    {
        if (aimAction != null)
            aimAction.action.Disable();
    }

    private void Update()
    {
        HandleAiming();
    }

    private void HandleAiming()
    {
        bool gamepadUsed = Gamepad.current != null && aimAction != null && aimAction.action.ReadValue<Vector2>().sqrMagnitude > 0.05f;

        if (gamepadUsed)
        {
            Vector2 aimInput = aimAction.action.ReadValue<Vector2>();
            Vector3 aimDirection = new Vector3(aimInput.x, 0f, aimInput.y);
            
            if (aimDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(aimDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 15f);
            }
        }
        else if (Mouse.current != null)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray cameraRay = mainCamera.ScreenPointToRay(mousePos);

            if (groundPlane.Raycast(cameraRay, out float distanceToPlane))
            {
                Vector3 targetPoint = cameraRay.GetPoint(distanceToPlane);
                
                targetPoint.y = transform.position.y;
                
                Vector3 lookDirection = targetPoint - transform.position;
                if (lookDirection.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 20f);
                }
            }
        }
    }
}
