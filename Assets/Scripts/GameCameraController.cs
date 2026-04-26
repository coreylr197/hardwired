using UnityEngine;

/// <summary>
/// Smoothly shifts the camera upward when the player approaches the top of the screen,
/// then returns it to the base position when the player moves away.
/// </summary>
public class GameCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Vertical Nudge")]
    [SerializeField] private float nudgeAmount = 1.5f;
    [SerializeField] private float nudgeThreshold = 0.75f;
    [SerializeField] private float smoothSpeed = 3f;

    private Camera cam;
    private Vector3 basePosition;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        basePosition = transform.position;
    }

    private void LateUpdate()
    {
        if (player == null) return;

        float targetY = CalculateTargetY();
        Vector3 target = new Vector3(basePosition.x, targetY, basePosition.z);

        transform.position = Vector3.Lerp(transform.position, target, smoothSpeed * Time.deltaTime);
    }

    private float CalculateTargetY()
    {
        // Convert the player's world Y to a 0–1 value within the camera's vertical range
        float camHalfHeight = cam.orthographicSize;
        float camTop = basePosition.y + camHalfHeight;
        float camBottom = basePosition.y - camHalfHeight;

        float playerNormalized = Mathf.InverseLerp(camBottom, camTop, player.position.y);

        // Only nudge when the player is in the upper portion of the screen (above threshold)
        if (playerNormalized >= nudgeThreshold)
        {
            // Scale nudge amount proportionally as player gets closer to the very top
            float nudgeFactor = Mathf.InverseLerp(nudgeThreshold, 1f, playerNormalized);
            return basePosition.y + (nudgeAmount * nudgeFactor);
        }

        return basePosition.y;
    }
}
