using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the UpButton behaviour:
///   - Toggles the camera between its original Y and a target Y on each press.
///   - Disables GameCameraController while the camera is panned up so they don't conflict.
///   - Flips the button sprite upside-down when the camera is at the original position
///     and restores it when the camera has moved up.
///   - Runs a continuous pulse (scale in/out) animation on the button.
///   - Hides the button only when StartButton is pressed AND all PlaceholderSlots are filled.
/// </summary>
public class UpButtonController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float targetCameraY = 5f;
    [SerializeField] private float cameraMoveDuration = 0.5f;

    [Header("References")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Transform placeholdersParent;

    [Header("Pulse Animation")]
    [SerializeField] private float pulseScaleAmount = 0.08f;
    [SerializeField] private float pulseSpeed = 1.5f;

    // ── Internals ─────────────────────────────────────────────────────────────
    private Button upButton;
    private RectTransform rectTransform;
    private Vector3 originalScale;
    private float originalCameraY;
    private bool isCameraUp = false;
    private bool isMoving = false;
    private GameCameraController gameCameraController;

    private void Awake()
    {
        upButton = GetComponent<Button>();
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
    }

    private void Start()
    {
        if (targetCamera != null)
        {
            originalCameraY = targetCamera.transform.position.y;
            gameCameraController = targetCamera.GetComponent<GameCameraController>();
        }

        upButton.onClick.AddListener(OnUpButtonClicked);

        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);

        if (resetButton != null)
            resetButton.onClick.AddListener(OnResetClicked);

        // Begin in the "camera down" state — sprite is flipped upside-down.
        ApplyFlip(flipped: true);

        StartCoroutine(PulseRoutine());
    }

    // ── Button Callbacks ──────────────────────────────────────────────────────

    /// <summary>Toggles the camera position up or back to original.</summary>
    public void OnUpButtonClicked()
    {
        if (isMoving) return;

        float destination = isCameraUp ? originalCameraY : targetCameraY;
        StartCoroutine(MoveCameraToY(destination));
    }

    private void OnStartClicked()
    {
        if (!AllSlotsFilled()) return;
        gameObject.SetActive(false);
    }

    private void OnResetClicked()
    {
        // Scene reloads on reset — UpButton comes back active automatically.
    }

    // ── Slot Validation ───────────────────────────────────────────────────────

    /// <summary>Returns true only when every PlaceholderSlot under placeholdersParent is filled.</summary>
    private bool AllSlotsFilled()
    {
        if (placeholdersParent == null) return true;

        for (int i = 0; i < placeholdersParent.childCount; i++)
        {
            var slot = placeholdersParent.GetChild(i).GetComponent<PlaceholderSlot>();
            if (slot != null && !slot.IsFilled)
                return false;
        }

        return true;
    }

    // ── Camera Movement ───────────────────────────────────────────────────────

    private IEnumerator MoveCameraToY(float destinationY)
    {
        isMoving = true;

        if (gameCameraController != null)
            gameCameraController.enabled = false;

        Vector3 startPos = targetCamera.transform.position;
        Vector3 endPos = new Vector3(startPos.x, destinationY, startPos.z);
        float elapsed = 0f;

        while (elapsed < cameraMoveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / cameraMoveDuration);
            targetCamera.transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        targetCamera.transform.position = endPos;
        isCameraUp = !isCameraUp;

        if (!isCameraUp && gameCameraController != null)
            gameCameraController.enabled = true;

        ApplyFlip(flipped: !isCameraUp);

        isMoving = false;
    }

    // ── Sprite Flip ───────────────────────────────────────────────────────────

    private void ApplyFlip(bool flipped)
    {
        Vector3 scale = originalScale;
        scale.y = flipped ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);
        rectTransform.localScale = scale;
    }

    // ── Pulse Animation ───────────────────────────────────────────────────────

    private IEnumerator PulseRoutine()
    {
        while (true)
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed * Mathf.PI * 2f) + 1f) / 2f;
            float scaleMod = 1f + pulseScaleAmount * t;

            Vector3 current = rectTransform.localScale;
            float ySign = Mathf.Sign(current.y);
            rectTransform.localScale = new Vector3(
                Mathf.Abs(originalScale.x) * scaleMod,
                ySign * Mathf.Abs(originalScale.y) * scaleMod,
                originalScale.z
            );

            yield return null;
        }
    }
}
