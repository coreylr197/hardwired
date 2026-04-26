using System.Collections;
using UnityEngine;

/// <summary>
/// Drives the MovingPlatform animator cycle in sync with the player's tile-based timing.
/// Collider enable/disable is handled by OpenIdleColliderBehaviour on the Open_Idle state.
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Collider2D))]
public class MovingPlatformController : MonoBehaviour
{
    [Header("Timing — must match PlayerController values")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float tileSize = 1f;

    private float PhaseDuration => (3f * tileSize) / moveSpeed;

    private static readonly int AnimIsOpen = Animator.StringToHash("IsOpen");

    private Animator animator;
    private Collider2D platformCollider;
    private Coroutine cycleCoroutine;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        platformCollider = GetComponent<Collider2D>();

        // Start with collider off — StateMachineBehaviour will enable it at the right time
        platformCollider.enabled = false;
        animator.SetBool(AnimIsOpen, false);
    }

    private void OnEnable()
    {
        PlayerController.OnExecutionStarted += HandleExecutionStarted;
        PlayerController.OnExecutionStopped += HandleExecutionStopped;
    }

    private void OnDisable()
    {
        PlayerController.OnExecutionStarted -= HandleExecutionStarted;
        PlayerController.OnExecutionStopped -= HandleExecutionStopped;
    }

    private void HandleExecutionStarted()
    {
        if (cycleCoroutine != null) StopCoroutine(cycleCoroutine);
        cycleCoroutine = StartCoroutine(RunCycle());
    }

    private void HandleExecutionStopped()
    {
        if (cycleCoroutine != null)
        {
            StopCoroutine(cycleCoroutine);
            cycleCoroutine = null;
        }

        platformCollider.enabled = false;
        animator.SetBool(AnimIsOpen, false);
    }

    private IEnumerator RunCycle()
    {
        SetOpen(true);

        while (true)
        {
            yield return new WaitForSeconds(PhaseDuration);
            SetOpen(false);

            yield return new WaitForSeconds(PhaseDuration);
            SetOpen(true);
        }
    }

    /// <summary>Drives the IsOpen animator bool. Collider is managed by OpenIdleColliderBehaviour.</summary>
    private void SetOpen(bool open)
    {
        animator.SetBool(AnimIsOpen, open);
    }
}
