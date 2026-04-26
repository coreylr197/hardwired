using System.Collections;
using UnityEngine;

/// <summary>
/// Slides the platform (and all children, including Switch) a set number of tiles
/// to the right when SwitchController.OnSwitchActivated fires.
/// Carries the player if they are standing on top of the platform during the slide.
/// Resets on execution stopped.
/// </summary>
public class FloatingPlatformController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private int slideTiles = 3;
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private float moveSpeed = 3f;

    private Vector3 startPosition;
    private Vector3 previousPosition;
    private Coroutine slideCoroutine;
    private PlayerController cachedPlayer;

    private void Awake()
    {
        startPosition = transform.position;
        previousPosition = startPosition;
    }

    private void OnEnable()
    {
        SwitchController.OnSwitchActivated += HandleSwitchActivated;
        PlayerController.OnExecutionStarted += HandleExecutionStarted;
        PlayerController.OnExecutionStopped += HandleReset;
    }

    private void OnDisable()
    {
        SwitchController.OnSwitchActivated -= HandleSwitchActivated;
        PlayerController.OnExecutionStarted -= HandleExecutionStarted;
        PlayerController.OnExecutionStopped -= HandleReset;
    }

    private void HandleExecutionStarted()
    {
        cachedPlayer = FindAnyObjectByType<PlayerController>();
    }

    private void HandleSwitchActivated()
    {
        if (slideCoroutine != null) return; // already sliding or done
        slideCoroutine = StartCoroutine(SlideRight());
    }

    private void HandleReset()
    {
        if (slideCoroutine != null)
        {
            StopCoroutine(slideCoroutine);
            slideCoroutine = null;
        }

        transform.position = startPosition;
        previousPosition = startPosition;
    }

    private IEnumerator SlideRight()
    {
        Vector3 target = startPosition + Vector3.right * (slideTiles * tileSize);

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            previousPosition = transform.position;
            transform.position = Vector3.MoveTowards(
                transform.position, target, moveSpeed * tileSize * Time.deltaTime);

            TryCarryPlayer();
            yield return null;
        }

        transform.position = target;
        previousPosition = target;
        slideCoroutine = null;
    }

    /// <summary>Pushes the player horizontally by the same delta the platform moved this frame.</summary>
    private void TryCarryPlayer()
    {
        if (cachedPlayer == null) return;

        Transform player = cachedPlayer.transform;
        var playerCol = player.GetComponent<Collider2D>();
        var platformCol = GetComponent<Collider2D>();

        if (playerCol == null || platformCol == null) return;

        float playerBottom = player.position.y - playerCol.bounds.extents.y;
        float platformTop = transform.position.y + platformCol.bounds.extents.y;
        float verticalTolerance = tileSize * 0.25f;
        float horizontalTolerance = platformCol.bounds.extents.x + playerCol.bounds.extents.x;

        bool standingOnTop = Mathf.Abs(playerBottom - platformTop) < verticalTolerance;
        bool horizontalOverlap = Mathf.Abs(player.position.x - transform.position.x) < horizontalTolerance;

        if (standingOnTop && horizontalOverlap)
        {
            float horizontalDelta = transform.position.x - previousPosition.x;
            player.position += new Vector3(horizontalDelta, 0f, 0f);
        }
    }
}
