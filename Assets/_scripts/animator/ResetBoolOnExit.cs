using UnityEngine;

public class ResetBoolOnExit : StateMachineBehaviour
{
    public string boolName = "isAttacking";

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool(boolName, false);
    }
}
