using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using LogicGate;

/// <summary>
/// Attach to a UGUI button. Drag it onto a PlaceholderSlot to assign a command.
/// </summary>
[RequireComponent(typeof(Image))]
public class DraggableButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Command")]
    [SerializeField] private CommandType commandType;

    [Header("Ghost Settings")]
    [SerializeField] private float ghostAlpha = 0.55f;

    private Canvas canvas;
    private RectTransform ghostRect;
    private Image ghostImage;
    private bool isDragging;
    private Camera mainCamera;
    private PlaceholderSlot currentHoveredSlot;
    private List<PlaceholderSlot> allSlots;

    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        mainCamera = Camera.main;
    }

    private void Start()
    {
        // Cache all slots once at start
        allSlots = new List<PlaceholderSlot>(
            FindObjectsByType<PlaceholderSlot>(FindObjectsSortMode.None));
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        CreateGhost();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging) return;
        isDragging = false;

        if (currentHoveredSlot != null)
        {
            var tmp = GetComponentInChildren<TextMeshProUGUI>();
            TMP_FontAsset font = tmp != null ? tmp.font : null;

            currentHoveredSlot.SetCommand(commandType, font);
            SoundManager.Instance?.PlayCommandPlacedSoundSound(); // <-- ADD THIS

            currentHoveredSlot.SetHoverHighlight(false);
            currentHoveredSlot = null;
        }

        DestroyGhost();
    }


    private void Update()
    {
        if (!isDragging) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        MoveGhostToMouse(mouseScreenPos);
        CheckSlotHover(mouseScreenPos);
    }

    private void CreateGhost()
    {
        var original = GetComponent<Image>();
        ghostRect = new GameObject("DragGhost").AddComponent<RectTransform>();
        ghostRect.SetParent(canvas.transform, false);
        ghostRect.SetAsLastSibling();
        ghostRect.sizeDelta = GetComponent<RectTransform>().sizeDelta;

        ghostImage = ghostRect.gameObject.AddComponent<Image>();
        ghostImage.sprite = original.sprite;
        ghostImage.raycastTarget = false;
        Color c = original.color;
        c.a = ghostAlpha;
        ghostImage.color = c;

        // Copy label text if present
        var originalTMP = GetComponentInChildren<TextMeshProUGUI>();
        if (originalTMP != null)
        {
            var ghostTMP = new GameObject("GhostLabel").AddComponent<TextMeshProUGUI>();
            ghostTMP.transform.SetParent(ghostRect, false);
            ghostTMP.text = originalTMP.text;
            ghostTMP.font = originalTMP.font;
            ghostTMP.fontSize = originalTMP.fontSize;
            ghostTMP.alignment = originalTMP.alignment;
            ghostTMP.color = new Color(originalTMP.color.r, originalTMP.color.g, originalTMP.color.b, ghostAlpha);
            ghostTMP.raycastTarget = false;
        }
    }

    private void DestroyGhost()
    {
        if (ghostRect != null)
        {
            Destroy(ghostRect.gameObject);
            ghostRect = null;
            ghostImage = null;
        }
    }

    private void MoveGhostToMouse(Vector2 mouseScreenPos)
    {
        if (ghostRect == null) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.GetComponent<RectTransform>(),
            mouseScreenPos,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : mainCamera,
            out Vector2 localPos);
        ghostRect.localPosition = localPos;
    }

    private void CheckSlotHover(Vector2 mouseScreenPos)
    {
        // Convert mouse to world position for world-space slot overlap
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(
            new Vector3(mouseScreenPos.x, mouseScreenPos.y, -mainCamera.transform.position.z));
        worldPos.z = 0f;

        PlaceholderSlot newHovered = null;
        foreach (var slot in allSlots)
        {
            var col = slot.GetComponent<Collider2D>();
            if (col != null && col.OverlapPoint(worldPos))
            {
                newHovered = slot;
                break;
            }
        }

        if (newHovered != currentHoveredSlot)
        {
            currentHoveredSlot?.SetHoverHighlight(false);
            currentHoveredSlot = newHovered;
            currentHoveredSlot?.SetHoverHighlight(true);
        }
    }
}
