using UnityEngine;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance {  get; private set; }
    private InputSystem_Actions inputActions;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        inputActions = new InputSystem_Actions();

        inputActions.Player.Enable();
    }

    public Vector2 GetMovementVectorNormalized() => inputActions.Player.Move.ReadValue<Vector2>();
}
