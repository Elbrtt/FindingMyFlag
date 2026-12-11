using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private const string PLAYER_MOVE_ANIMATOR = "IsMoving";
    private const string PLAYER_IS_CLIMBING = "IsClimbing";

    [SerializeField] private Player player;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        GameInput.Instance.OnInteract += Climb;
    }
    private void LateUpdate()
    {
        animator.SetBool(PLAYER_MOVE_ANIMATOR, player.IsPlayerMoving());
    }

    private void Climb()
    {
        Debug.Log("Climbing");
        animator.SetTrigger(PLAYER_IS_CLIMBING);
    }

    private void OnDestroy()
    {
        if (GameInput.Instance == null) return;
        GameInput.Instance.OnInteract -= Climb;
    }
}
