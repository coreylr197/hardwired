using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LogicGate;

/// <summary>
/// Executes a sequence of CommandType instructions using tile-based 2D platformer movement.
/// Drives the Animator and flips the sprite based on movement direction.
/// Switches Rigidbody2D to Dynamic when airborne so gravity applies naturally.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Tile Settings")]
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float jumpHeight = 1f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.55f;

    /// <summary>Fired when the player begins executing its command sequence.</summary>
    public static event Action OnExecutionStarted;

    /// <summary>Fired when the player finishes or is reset mid-execution.</summary>
    public static event Action OnExecutionStopped;

    /// <summary>Fired when the Hit command executes. Carries the player's world position.</summary>
    public static event Action<Vector3> OnHitExecuted;

    private static readonly int AnimIsMoving = Animator.StringToHash("IsMoving");
    private static readonly int AnimIsJumping = Animator.StringToHash("IsJumping");
    private static readonly int AnimHitTrigger = Animator.StringToHash("Hit");

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private bool isExecuting;
    private bool isScriptControlledAir;
    private Vector3 startPosition;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void FixedUpdate()
    {
        if (isScriptControlledAir) return;

        bool grounded = IsGrounded();

        if (grounded && rb.bodyType == RigidbodyType2D.Dynamic)
        {
            SnapToGround();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
        }
        else if (!grounded && rb.bodyType == RigidbodyType2D.Kinematic)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    /// <summary>Executes the list of commands from the placeholder slots in order.</summary>
    public void ExecuteCommands(List<CommandType> commands)
    {
        if (isExecuting) return;
        StartCoroutine(RunCommands(commands));
    }

    private IEnumerator RunCommands(List<CommandType> commands)
    {
        isExecuting = true;
        OnExecutionStarted?.Invoke();

        foreach (var command in commands)
        {
            yield return new WaitUntil(IsGrounded);
            EnsureKinematic();

            switch (command)
            {
                case CommandType.Run:
                    yield return StartCoroutine(Run());
                    break;
                case CommandType.Jump:
                    yield return StartCoroutine(Jump());
                    break;
                case CommandType.Wait:
                    yield return StartCoroutine(Wait());
                    break;
                case CommandType.Hit:
                    yield return StartCoroutine(Hit());
                    break;
                case CommandType.None:
                default:
                    break;
            }
        }

        SetAnimatorState(moving: false, jumping: false);
        isExecuting = false;
        OnExecutionStopped?.Invoke();
    }

    private IEnumerator Run()
    {
        const int runTiles = 3;
        SetAnimatorState(moving: true, jumping: false);
        spriteRenderer.flipX = false;

        for (int i = 0; i < runTiles; i++)
            yield return StartCoroutine(MoveToPosition(transform.position + Vector3.right * tileSize));

        SetAnimatorState(moving: false, jumping: false);
    }

    private IEnumerator Jump()
    {
        Vector3 peakPos = transform.position + new Vector3(tileSize, jumpHeight * tileSize, 0f);
        Vector3 landPos = peakPos + new Vector3(tileSize, -jumpHeight * tileSize, 0f);

        SetAnimatorState(moving: false, jumping: true);
        spriteRenderer.flipX = false;

        SoundManager.Instance?.PlayJumpSound(); // <-- ADD THIS

        isScriptControlledAir = true;
        EnsureKinematic();

        yield return StartCoroutine(MoveToPosition(peakPos));
        yield return StartCoroutine(MoveToPosition(landPos));

        isScriptControlledAir = false;

        SnapToGround();
        SetAnimatorState(moving: false, jumping: false);
    }

    private IEnumerator Wait()
    {
        const int waitTiles = 3;
        float waitDuration = waitTiles / moveSpeed;
        SetAnimatorState(moving: false, jumping: false);
        yield return new WaitForSeconds(waitDuration);
    }

    // Plays the Hit animation, fires the hit event, then waits for the clip to finish.
    private IEnumerator Hit()
    {
        SetAnimatorState(moving: false, jumping: false);
        animator.SetTrigger(AnimHitTrigger);

        SoundManager.Instance?.PlayHitSound(); // <-- ADD THIS


        // Notify listeners (SwitchController) with the player's current position
        OnHitExecuted?.Invoke(transform.position);

        // Wait for the Hit animation state to start, then wait for it to finish
        yield return null; // one frame for the trigger to be picked up
        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).IsName("Player_Hit"));
        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f &&
            !animator.IsInTransition(0));
    }

    private IEnumerator MoveToPosition(Vector3 target)
    {
        float horizontalDelta = target.x - transform.position.x;
        if (Mathf.Abs(horizontalDelta) > 0.001f)
            spriteRenderer.flipX = horizontalDelta < 0f;

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, target, moveSpeed * tileSize * Time.deltaTime);
            yield return null;
        }

        transform.position = target;
    }

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position, Vector2.down, groundCheckDistance, groundLayer);
        return hit.collider != null;
    }

    private void EnsureKinematic()
    {
        if (rb.bodyType != RigidbodyType2D.Kinematic)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void SetAnimatorState(bool moving, bool jumping)
    {
        if (animator == null) return;
        animator.SetBool(AnimIsMoving, moving);
        animator.SetBool(AnimIsJumping, jumping);
    }

    private void SnapToGround()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position, Vector2.down, tileSize * 2f, groundLayer);
        if (hit.collider != null)
            transform.position = new Vector3(transform.position.x,
                hit.point.y + tileSize * 0.5f, transform.position.z);
    }

    /// <summary>Resets the player back to its original starting position.</summary>
    public void ResetPosition()
    {
        StopAllCoroutines();
        isExecuting = false;
        isScriptControlledAir = false;
        transform.position = startPosition;
        EnsureKinematic();
        SetAnimatorState(moving: false, jumping: false);
        spriteRenderer.flipX = false;
        OnExecutionStopped?.Invoke();
    }
}
