using System.Collections;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private const string PLAYER_MOVE_ANIMATOR = "IsMoving";
    private const string PLAYER_IS_CLIMBING = "IsClimbing";

    [SerializeField] private Player player;
    [SerializeField] private string idleStateName = "Idle";
    [SerializeField] private float enterTimeout = 1f;
    [SerializeField] private float finishTimeout = 8f;

    private Animator animator;
    private Coroutine safetyRoutine;
    private bool climbEntered;

    public bool IsClimbing { get; private set; }

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayFootsteps()
    {
        if (AudioManager.Instance == null) return;
        if (player.IsFalling()) return;
        AudioManager.Instance.PlayGameVolume(AudioManager.GameAudio.footsteps, transform.position);
    }

    private void LateUpdate()
    {
        animator.SetBool(PLAYER_MOVE_ANIMATOR, player.IsPlayerMoving());
    }

    private void OnAnimatorMove()
    {
        if (!IsClimbing) return;
        player.MoveBy(animator.deltaPosition);
    }

    public void PlayClimb()
    {
        if (IsClimbing) return;
        IsClimbing = true;
        climbEntered = false;
        animator.SetTrigger(PLAYER_IS_CLIMBING);
        safetyRoutine = StartCoroutine(SafetyTimeout());
    }

    public void OnClimbStateEntered()
    {
        if (IsClimbing) climbEntered = true;
    }

    public void OnClimbStateExited()
    {
        if (IsClimbing && climbEntered) EndClimb();
    }

    public void CancelClimb()
    {
        bool wasClimbing = IsClimbing;
        EndClimb();
        if (wasClimbing) animator.Play(idleStateName, 0, 0f);
    }

    private IEnumerator SafetyTimeout()
    {
        float t = 0f;
        while (!climbEntered && t < enterTimeout)
        {
            t += Time.deltaTime;
            yield return null;
        }

        if (!climbEntered)
        {
            Debug.LogWarning("State Climb tidak pernah dimasuki. Cek transition Any State -> Climb dan trigger IsClimbing.");
            EndClimb();
            yield break;
        }

        t = 0f;
        while (IsClimbing && t < finishTimeout)
        {
            t += Time.deltaTime;
            yield return null;
        }

        if (IsClimbing)
        {
            Debug.LogWarning("Climb melewati finishTimeout, dipaksa selesai.");
            EndClimb();
        }
    }

    private void EndClimb()
    {
        if (safetyRoutine != null) StopCoroutine(safetyRoutine);
        safetyRoutine = null;
        IsClimbing = false;
        climbEntered = false;
        animator.ResetTrigger(PLAYER_IS_CLIMBING);
    }
}
