using UnityEngine;
using TMPro;
using LogicGate;

/// <summary>
/// A world-space slot that holds a CommandType assigned via drag-and-drop from a DraggableButton.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlaceholderSlot : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Color emptyColor = Color.white;
    [SerializeField] private Color runColor = new Color(0.4f, 0.8f, 0.4f);
    [SerializeField] private Color jumpColor = new Color(0.4f, 0.6f, 1f);
    [SerializeField] private Color waitColor = new Color(1f, 0.8f, 0.3f);
    [SerializeField] private Color hitColor = new Color(0.9f, 0.3f, 0.3f);
    [SerializeField] private Color hoverColor = new Color(0.9f, 0.9f, 0.5f, 0.7f);

    [Header("Label")]
    [SerializeField] private TextMeshPro label;
    [SerializeField] private float labelFontSize = 24f;

    public CommandType AssignedCommand { get; private set; } = CommandType.None;
    public bool IsFilled => AssignedCommand != CommandType.None;

    private SpriteRenderer spriteRenderer;
    private Color baseColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = emptyColor;
        spriteRenderer.color = baseColor;

        if (label == null)
        {
            var labelObj = new GameObject("SlotLabel");
            labelObj.transform.SetParent(transform);
            labelObj.transform.localPosition = Vector3.zero;
            labelObj.transform.localScale = Vector3.one * 0.15f;
            label = labelObj.AddComponent<TextMeshPro>();
            label.alignment = TextAlignmentOptions.Center;
            label.sortingOrder = spriteRenderer.sortingOrder + 1;
        }

        label.fontSize = labelFontSize;
        SetCommand(CommandType.None, null);
    }

    /// <summary>Assigns a command to this slot and updates its visual state.</summary>
    /// <param name="command">The command type to assign.</param>
    /// <param name="font">Font to use for the slot label. Falls back to the existing font if null.</param>
    public void SetCommand(CommandType command, TMP_FontAsset font)
    {
        AssignedCommand = command;
        baseColor = command switch
        {
            CommandType.Run => runColor,
            CommandType.Jump => jumpColor,
            CommandType.Wait => waitColor,
            CommandType.Hit => hitColor,
            _ => emptyColor
        };
        spriteRenderer.color = baseColor;

        if (label != null)
        {
            label.text = command == CommandType.None ? "" : command.ToString();
            label.fontSize = labelFontSize;
            if (font != null)
                label.font = font;
        }
    }

    /// <summary>Highlight the slot while a drag is hovering over it.</summary>
    public void SetHoverHighlight(bool hovering)
    {
        spriteRenderer.color = hovering ? hoverColor : baseColor;
    }
}
