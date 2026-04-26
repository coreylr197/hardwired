using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System; 
/// <summary>
/// Central manager for all scene loading, reloading, level progression,
/// quitting, and UI panel toggling (settings, how-to-play, etc.).
/// Attach one instance to a persistent GameObject per scene, or use a singleton.
/// </summary>
public class GameSceneManager : MonoBehaviour
{
    [Header("UI Panels (optional — assign per scene)")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject pausePanel;


    private static GameSceneManager instance;
    /// <summary>Global access point to the persistent GameSceneManager instance.</summary>
    public static GameSceneManager Instance => instance;

    /// <summary>
    /// True while a scene reload (same scene) is in progress.
    /// SceneTransitionController reads this to skip the swipe animation.
    /// </summary>
    public bool IsReloading { get; private set; }


    private void Awake()
    {
        if (instance != null && instance != this)
        {
            // Destroy the old persistent instance so this scene's wired buttons
            // always reference their own GameSceneManager correctly.
            Destroy(instance.gameObject);
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }


    // -------------------------------------------------------------------------
    // Scene Loading
    // -------------------------------------------------------------------------

    /// <summary>Loads a scene by its exact name as registered in Build Settings.</summary>
    /// <summary>Loads a scene by its exact name as registered in Build Settings.</summary>
    public void LoadScene(string sceneName)
    {
        IsReloading = false;
        TriggerTransition(() => SceneManager.LoadScene(sceneName));
    }

    /// <summary>Loads a scene by its Build Settings index.</summary>
    public void LoadSceneByIndex(int buildIndex)
    {
        IsReloading = false;
        TriggerTransition(() => SceneManager.LoadScene(buildIndex));
    }

    /// <summary>Reloads the currently active scene. Does NOT play the swipe transition.</summary>
    public void ReloadCurrentScene()
    {
        IsReloading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>Loads the next scene in Build Settings order. Loops back to 0 if at the end.</summary>
    public void LoadNextScene()
    {
        IsReloading = false;
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings)
            next = 0;
        TriggerTransition(() => SceneManager.LoadScene(next));
    }

    /// <summary>Loads the previous scene in Build Settings order.</summary>
    public void LoadPreviousScene()
    {
        IsReloading = false;
        int prev = SceneManager.GetActiveScene().buildIndex - 1;
        if (prev < 0)
            prev = SceneManager.sceneCountInBuildSettings - 1;
        TriggerTransition(() => SceneManager.LoadScene(prev));
    }

    // Delegates the load to SceneTransitionController if one exists, otherwise loads immediately.
    private void TriggerTransition(Action loadAction)
    {
        if (SceneTransitionController.Instance != null)
            SceneTransitionController.Instance.Transition(loadAction);
        else
        {
            Time.timeScale = 1f;
            loadAction();
        }
    }


    // -------------------------------------------------------------------------
    // Application
    // -------------------------------------------------------------------------

    /// <summary>Quits the game. Works in builds; stops play mode in the Editor.</summary>
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // -------------------------------------------------------------------------
    // UI Panel Toggles
    // -------------------------------------------------------------------------

    /// <summary>Toggles the settings panel on or off.</summary>
    public void ToggleSettingsPanel()
    {
        TogglePanel(settingsPanel);
    }

    /// <summary>Toggles the how-to-play panel on or off.</summary>
    public void ToggleHowToPlayPanel()
    {
        TogglePanel(howToPlayPanel);
    }

    /// <summary>Toggles the pause panel on or off and pauses/unpauses time accordingly.</summary>
    public void TogglePausePanel()
    {
        if (pausePanel == null) return;
        bool opening = !pausePanel.activeSelf;
        pausePanel.SetActive(opening);
        Time.timeScale = opening ? 0f : 1f;
    }

    /// <summary>Closes all managed panels and restores time scale.</summary>
    public void CloseAllPanels()
    {
        SetPanelActive(settingsPanel, false);
        SetPanelActive(howToPlayPanel, false);
        SetPanelActive(pausePanel, false);
        Time.timeScale = 1f;
    }

    /// <summary>Opens a panel by direct reference — useful for non-standard panels.</summary>
    public void OpenPanel(GameObject panel)
    {
        SetPanelActive(panel, true);
    }

    /// <summary>Closes a panel by direct reference.</summary>
    public void ClosePanel(GameObject panel)
    {
        SetPanelActive(panel, false);
    }

    // -------------------------------------------------------------------------
    // Private Helpers
    // -------------------------------------------------------------------------

    private void TogglePanel(GameObject panel)
    {
        if (panel == null) return;
        panel.SetActive(!panel.activeSelf);
    }

    private void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null)
            panel.SetActive(active);
    }

  
}
