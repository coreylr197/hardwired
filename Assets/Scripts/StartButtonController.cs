using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using LogicGate;

/// <summary>
/// Reads all PlaceholderSlots in order and fires the player's command sequence.
/// Only triggers when all slots are filled.
/// </summary>
[RequireComponent(typeof(Button))]
public class StartButtonController : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Transform placeholdersParent; // Assign the Placeholders GameObject

    private Button startButton;

    private void Awake()
    {
        startButton = GetComponent<Button>();
        startButton.onClick.AddListener(OnStartClicked);
    }

    /// <summary>Validates all slots are filled, then triggers the player's execution.</summary>
    public void OnStartClicked()
    {
        var slots = GetSlotsInOrder();
        foreach (var slot in slots)
        {
            if (!slot.IsFilled)
            {
                Debug.Log("Not all slots are filled yet.");
                SoundManager.Instance?.PlayActionRequiredSoundSound(); // <-- ADD THIS

                return;
            }
        }

        var commands = new List<CommandType>();
        foreach (var slot in slots)
            commands.Add(slot.AssignedCommand);

        SoundManager.Instance?.PlayStartSound(); // <-- ADD THIS

        player.ResetPosition();
        player.ExecuteCommands(commands);
    }

    private List<PlaceholderSlot> GetSlotsInOrder()
    {
        var slots = new List<PlaceholderSlot>();
        if (placeholdersParent == null) return slots;

        for (int i = 0; i < placeholdersParent.childCount; i++)
        {
            var slot = placeholdersParent.GetChild(i).GetComponent<PlaceholderSlot>();
            if (slot != null) slots.Add(slot);
        }
        return slots;
    }
}
