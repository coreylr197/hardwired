using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public GameObject pauseMenu;
    private bool isPaused;

    public GameObject settingsMenu;

    private void Start()
    {
        isPaused = false;
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
        if (settingsMenu != null)
        {
            settingsMenu.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePauseMenu();
        }
    }

    public void TogglePauseMenu()
    {
        if (pauseMenu != null)
        {
            if (isPaused == false)
            {
                pauseMenu.SetActive(true);
                isPaused = true;
                PlayGamePausedSound();
            }
            else if (isPaused == true)
            {
                CloseAllPanels();
                isPaused = false;
                PlayGameUnpausedSound();
            }
        }
    }

    public void ClosePauseMenu()
    {
        isPaused = false;
        CloseAllPanels();
        PlayGameUnpausedSound();
    }

    public void OpenSettingsMenu()
    {
        settingsMenu.SetActive(true);
        isPaused = true;
        Debug.Log("Settings Menu Open");
    }

    public void CloseSettingsMenu()
    {
        settingsMenu.SetActive(false);
        isPaused = false;
        Debug.Log("Settings Menu Closed");
    }

    public void LoadScene(string sceneName)
    {
        if (GameSceneManager.Instance == null)
        {
            return;
        }

        GameSceneManager.Instance.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }

    private void CloseAllPanels()
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
        if (settingsMenu != null)
        {
            settingsMenu.SetActive(false);
        }
    }

    private void PlayGamePausedSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayGamePausedSound();
        }
    }

    private void PlayGameUnpausedSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayGameUnpausedSound();
        }
    }
}
