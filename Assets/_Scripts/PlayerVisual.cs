using System.Collections;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private const string PLAYER_MOVE_ANIMATOR = "IsMoving";
    private const string PLAYER_IS_CLIMBING = "IsClimbing";
    private const string CLIMB_TAG = "Climb";

    [SerializeField] private Player player;
    [SerializeField] private float enterTimeout = 1f;
    [SerializeField] private float finishTimeout = 8f;

    private Animator animator;
    private Vector3 restLocalPos;
    private Quaternion restLocalRot;

    public bool IsClimbing { get; private set; }

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;
        restLocalPos = transform.position;
        restLocalRot = transform.localRotation;
    }
    private void LateUpdate()
    {
        animator.SetBool(PLAYER_MOVE_ANIMATOR, player.IsPlayerMoving());
        if (IsClimbing) TransferToPlayer();
    }

    public void PlayClimb()
    {
        if (IsClimbing) return;
        IsClimbing = true;
        animator.applyRootMotion = true;
        animator.SetTrigger(PLAYER_IS_CLIMBING);
        StartCoroutine(WatchClimb());
    }

    public void CancelClimb()
    {
        StopAllCoroutines();
        animator.ResetTrigger(PLAYER_IS_CLIMBING);
        animator.applyRootMotion = false;
        IsClimbing = false;
    }

    private IEnumerator WatchClimb()
    {
        float timer = 0f;
        while (!InClimbState() && timer < enterTimeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        timer = 0f;
        while (InClimbState() && timer < finishTimeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        TransferToPlayer();
        animator.applyRootMotion = false;
        IsClimbing = false;
    }

    private void TransferToPlayer()
    {
        Vector3 expected = player.transform.TransformPoint(restLocalPos);
        Vector3 delta = transform.position - expected;
        if (delta.sqrMagnitude > 0f) player.MoveBy(delta);
        transform.SetLocalPositionAndRotation(restLocalPos, restLocalRot);
    }

    private bool InClimbState() => animator.GetCurrentAnimatorStateInfo(0).IsTag(CLIMB_TAG);

}
