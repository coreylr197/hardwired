using UnityEngine;
using UnityEngine.UI;

public class ResetButton : MonoBehaviour
{

    private Button resetButton;

    private void Awake()
    {
        resetButton = GetComponent<Button>();
        resetButton.onClick.AddListener(OnResetClicked);
    }
    public void OnResetClicked()
    {
        SoundManager.Instance?.PlayResetSound(); // <-- ADD THIS

        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.ReloadCurrentScene(); 
        }
    }
}
