using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSounds : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [Header("Music Track Selection")]
    [Tooltip("Set to 0, 1, or 2 to select a music track on click. Leave at -1 to skip track selection.")]
    [SerializeField] private int trackIndex = -1;

    private SoundManager soundManager;

    private void Start()
    {
        soundManager = FindObjectOfType<SoundManager>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (soundManager != null)
        {
            soundManager.PlayButtonHoverSound();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayButtonSelectedSound();
        }

        SelectTrack();
    }

    /// <summary>Called manually from Button's OnClick event in the Inspector.</summary>
    public void OnButtonClick()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayButtonSelectedSound();
        }

        SelectTrack();
    }

    private void SelectTrack()
    {
        if (trackIndex >= 0 && MusicManager.Instance != null)
        {
            MusicManager.Instance.SelectTrack(trackIndex);
        }
    }
}
