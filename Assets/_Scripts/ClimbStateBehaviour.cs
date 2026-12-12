using UnityEngine;

public class ClimbStateBehaviour : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PlayerVisual visual = animator.GetComponent<PlayerVisual>();
        if (visual != null) visual.OnClimbStateEntered();
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log($"Climb exit, normalizedTime = {stateInfo.normalizedTime:F2}");
        PlayerVisual visual = animator.GetComponent<PlayerVisual>();
        if (visual != null) visual.OnClimbStateExited();
    }
}
