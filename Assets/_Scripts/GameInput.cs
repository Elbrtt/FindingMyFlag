using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }
    private InputSystem_Actions inputActions;

    public Action OnToggleSettings;
    public Action OnInteract;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        inputActions = new InputSystem_Actions();

        inputActions.Player.Enable();
        inputActions.Player.ToggleSettings.performed += ToggleSettingsPerformed;
        inputActions.Player.Interact.performed += InteractPerformed;
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        inputActions.Player.ToggleSettings.performed -= ToggleSettingsPerformed;
        inputActions.Player.Interact.performed -= InteractPerformed;
        inputActions.Player.Disable();
        inputActions.Dispose();
        Instance = null;
    }

    private void InteractPerformed(InputAction.CallbackContext obj)
    {
        OnInteract?.Invoke();
    }

    private void ToggleSettingsPerformed(InputAction.CallbackContext obj)
    {
        OnToggleSettings?.Invoke();
    }

    public Vector2 GetMovementVectorNormalized() => inputActions.Player.Move.ReadValue<Vector2>();
}
