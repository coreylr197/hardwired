using UnityEngine;

/// <summary>
/// Attached to the Open_Idle state in the MovingPlatform Animator.
/// Enables the platform collider only while Open_Idle is active.
/// </summary>
public class OpenIdleColliderBehaviour : StateMachineBehaviour
{
    /// <summary>Enable the collider the moment Open_Idle begins.</summary>
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var col = animator.GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
    }

    /// <summary>Disable the collider the moment Open_Idle exits (into Closing).</summary>
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var col = animator.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }
}
