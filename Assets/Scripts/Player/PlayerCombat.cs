using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(WeaponManager))]
public class PlayerCombat : MonoBehaviour
{
    [Header("Input Bindings")]
    [SerializeField] private InputActionReference fireAction;
    [SerializeField] private InputActionReference discardAction;

    private WeaponManager weaponManager;
    private bool isFiring;

    private void Awake()
    {
        weaponManager = GetComponent<WeaponManager>();
    }

    private void OnEnable()
    {
        if (fireAction != null)
        {
            fireAction.action.Enable();
            fireAction.action.started += OnFireStarted;
            fireAction.action.canceled += OnFireCanceled;
        }
        
        if (discardAction != null)
        {
            discardAction.action.Enable();
            discardAction.action.performed += OnDiscardPerformed;
        }
    }

    private void OnDisable()
    {
        if (fireAction != null)
        {
            fireAction.action.Disable();
            fireAction.action.started -= OnFireStarted;
            fireAction.action.canceled -= OnFireCanceled;
        }

        if (discardAction != null)
        {
            discardAction.action.Disable();
            discardAction.action.performed -= OnDiscardPerformed;
        }
    }

    private void OnFireStarted(InputAction.CallbackContext context)
    {
        isFiring = true;
    }

    private void OnFireCanceled(InputAction.CallbackContext context)
    {
        isFiring = false;
    }

    private void OnDiscardPerformed(InputAction.CallbackContext context)
    {
        weaponManager.DiscardCurrentWeapon();
    }

    private void Update()
    {
        if (isFiring && weaponManager.CurrentWeapon != null)
        {
            weaponManager.CurrentWeapon.TryShoot();
        }
    }
}
