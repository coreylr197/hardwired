using System;
using UnityEngine;

/// <summary>
/// Listens for the player's Hit command. If the player is exactly one tile away
/// and the switch has not already been flipped, plays Switch_Flipped then
/// Switch_Flipped_Idle and fires OnSwitchActivated for connected listeners.
/// A flipped switch ignores further hits.
/// </summary>
[RequireComponent(typeof(Animator))]
public class SwitchController : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private float hitReachTolerance = 0.3f;

    /// <summary>Fired once when the switch is successfully flipped.</summary>
    public static event Action OnSwitchActivated;

    private static readonly int AnimFlipTrigger = Animator.StringToHash("Flip");

    private Animator animator;
    private bool isFlipped;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        isFlipped = false;
    }

    private void OnEnable()
    {
        PlayerController.OnHitExecuted += HandleHit;
        PlayerController.OnExecutionStopped += HandleReset;
    }

    private void OnDisable()
    {
        PlayerController.OnHitExecuted -= HandleHit;
        PlayerController.OnExecutionStopped -= HandleReset;
    }

    private void HandleHit(Vector3 playerPosition)
    {
        if (isFlipped) return;

        // Check the player is on the same row (Y) and exactly one tile to the left
        float horizontalDistance = transform.position.x - playerPosition.x;
        float verticalDistance = Mathf.Abs(transform.position.y - playerPosition.y);

        bool oneTileAway = Mathf.Abs(horizontalDistance - tileSize) < hitReachTolerance;
        bool sameRow = verticalDistance < hitReachTolerance;

        if (!oneTileAway || !sameRow) return;

        isFlipped = true;
        animator.SetTrigger(AnimFlipTrigger);
        OnSwitchActivated?.Invoke();
        SoundManager.Instance?.PlaySwitchSound(); // <-- ADD THIS

    }

    private void HandleReset()
    {
        isFlipped = false;
        animator.Rebind();
        animator.Update(0f);
    }
}
