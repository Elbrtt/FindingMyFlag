using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }
    private InputSystem_Actions inputActions;
    private const string PLAYER_PREFS_BINDING = "GameInputBindings";
    public Action OnToggleSettings;
    public Action OnInteract;
    public Action OnRebindBinding;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        };

        inputActions = new InputSystem_Actions();
        if (PlayerPrefs.HasKey(PLAYER_PREFS_BINDING))
            inputActions.LoadBindingOverridesFromJson(PlayerPrefs.GetString(PLAYER_PREFS_BINDING));

        inputActions.Player.Enable();
        inputActions.Player.ToggleSettings.performed += ToggleSettingsPerformed;
        inputActions.Player.Interact.performed += InteractPerformed;
    }

    public enum Binding
    {
        Move_Up,
        Move_Down,
        Move_Left,
        Move_Right,
        Grab
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        inputActions.Player.ToggleSettings.performed -= ToggleSettingsPerformed;
        inputActions.Player.Interact.performed -= InteractPerformed;
        inputActions.Disable();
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

    public string GetBindingText(Binding binding)
    {
        switch (binding)
        {
            default:
            case Binding.Move_Up:
                return inputActions.Player.Move.bindings[2].ToDisplayString();
            case Binding.Move_Down:
                return inputActions.Player.Move.bindings[4].ToDisplayString();
            case Binding.Move_Left:
                return inputActions.Player.Move.bindings[6].ToDisplayString();
            case Binding.Move_Right:
                return inputActions.Player.Move.bindings[8].ToDisplayString();
            case Binding.Grab:
                return inputActions.Player.Interact.bindings[0].ToDisplayString();
        }
    }

    public void RebindBinding(Binding binding, Action onActionRebound)
    {
        inputActions.Player.Disable();

        InputAction targetInputAction;
        int bindingIndex;

        switch (binding)
        {
            default:
            case Binding.Move_Up:
                targetInputAction = inputActions.Player.Move;
                bindingIndex = 2;
                break;
            case Binding.Move_Down:
                targetInputAction = inputActions.Player.Move;
                bindingIndex = 4;
                break;
            case Binding.Move_Left:
                targetInputAction = inputActions.Player.Move;
                bindingIndex = 6;
                break;
            case Binding.Move_Right:
                targetInputAction = inputActions.Player.Move;
                bindingIndex = 8;
                break;
            case Binding.Grab:
                targetInputAction = inputActions.Player.Interact;
                bindingIndex = 0;
                break;
        }

        targetInputAction.PerformInteractiveRebinding(bindingIndex).OnComplete(callback =>
        {
            callback.Dispose();
            inputActions.Player.Enable();
            onActionRebound();

            PlayerPrefs.SetString(PLAYER_PREFS_BINDING, inputActions.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
            OnRebindBinding?.Invoke();
        })
        .OnCancel(callback =>
        {
            callback.Dispose();
            inputActions.Player.Enable();
            onActionRebound();
        })
        .Start();
    }

    public void EnableInput()
    {
        inputActions.Player.Enable();
    }
    public void DisableInput()
    {
        inputActions.Player.Disable();
    }

    public Vector2 GetMovementVectorNormalized() => inputActions.Player.Move.ReadValue<Vector2>();
}
