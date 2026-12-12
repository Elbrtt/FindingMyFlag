using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private const string PLAYER_MOVE_ANIMATOR = "IsMoving";

    [SerializeField] private Player player;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void LateUpdate()
    {
        animator.SetBool(PLAYER_MOVE_ANIMATOR,player.IsPlayerMoving());
    }
}
