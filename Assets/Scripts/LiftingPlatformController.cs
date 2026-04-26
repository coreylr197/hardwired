using System.Collections;
using UnityEngine;

/// <summary>
/// Moves the platform up a set number of tiles, holds, returns to the start position,
/// and holds there — all timed in tile units to stay in sync with player movement.
/// The cycle begins when the player presses the StartButton (PlayerController.OnExecutionStarted).
/// </summary>
public class LiftingPlatformController : MonoBehaviour
{
    [Header("Tile Settings — must match PlayerController values")]
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private float moveSpeed = 3f;

    [Header("Cycle Config (in tiles)")]
    [SerializeField] private int riseTiles = 3;
    [SerializeField] private int holdUpTiles = 3;
    [SerializeField] private int descendTiles = 3;
    [SerializeField] private int holdDownTiles = 3;

    private float TileDuration(int tiles) => (tiles * tileSize) / moveSpeed;

    private Vector3 startPosition;
    private Vector3 raisedPosition;
    private Vector3 previousPosition;
    private Coroutine cycleCoroutine;

    private PlayerController cachedPlayer;

    private void Awake()
    {
        startPosition = transform.position;
        raisedPosition = startPosition + Vector3.up * (riseTiles * tileSize);
        previousPosition = startPosition;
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
        cachedPlayer = FindAnyObjectByType<PlayerController>();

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

        transform.position = startPosition;
        previousPosition = startPosition;
    }

    private IEnumerator RunCycle()
    {
        while (true)
        {
            // Rise
            yield return StartCoroutine(MoveToPosition(raisedPosition));

            // Hold at top
            yield return new WaitForSeconds(TileDuration(holdUpTiles));

            // Descend
            yield return StartCoroutine(MoveToPosition(startPosition));

            // Hold at bottom
            yield return new WaitForSeconds(TileDuration(holdDownTiles));
        }
    }

    private IEnumerator MoveToPosition(Vector3 target)
    {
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
    }

    /// <summary>Pushes the player up by the same delta this platform moved if they are standing on it.</summary>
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
            float verticalDelta = transform.position.y - previousPosition.y;
            player.position += new Vector3(0f, verticalDelta, 0f);
        }
    }
}
