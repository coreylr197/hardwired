using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Drives a right-to-left panel swipe whenever a new scene is loaded.
/// Attach this to the SceneTransitionCanvas GameObject.
/// The panel starts off-screen to the right, sweeps across to cover the screen,
/// the scene loads, then the panel exits off-screen to the left.
/// </summary>
public class SceneTransitionController : MonoBehaviour
{
    public static SceneTransitionController Instance { get; private set; }

    [Header("References")]
    [SerializeField] private RectTransform transitionPanel;

    [Header("Swipe Settings")]
    [SerializeField] private float swipeDuration = 0.4f;
    [SerializeField] private AnimationCurve swipeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private float screenWidth;
    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        screenWidth = GetComponentInParent<Canvas>().GetComponent<RectTransform>().rect.width;
        PlacePanelOffRight();
    }

    /// <summary>
    /// Called by GameSceneManager. Runs the swipe-in animation, fires the load
    /// action, then swipe-out in the new scene.
    /// </summary>
    public void Transition(Action loadAction)
    {
        if (isTransitioning) return;
        StartCoroutine(TransitionRoutine(loadAction));
    }

    private IEnumerator TransitionRoutine(Action loadAction)
    {
        isTransitioning = true;
        Time.timeScale = 1f;

        // Swipe in: panel moves from right edge to centre (covering the screen)
        yield return StartCoroutine(MovePanel(screenWidth, 0f));

        loadAction();

        // Wait one frame so the new scene has initialised
        yield return null;

        // Swipe out: panel continues left, exiting off the left edge
        yield return StartCoroutine(MovePanel(0f, -screenWidth));

        PlacePanelOffRight();
        isTransitioning = false;
    }

    // Animates the panel's anchoredPosition.x between two values over swipeDuration.
    private IEnumerator MovePanel(float fromX, float toX)
    {
        float elapsed = 0f;
        while (elapsed < swipeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = swipeCurve.Evaluate(Mathf.Clamp01(elapsed / swipeDuration));
            transitionPanel.anchoredPosition = new Vector2(Mathf.LerpUnclamped(fromX, toX, t), 0f);
            yield return null;
        }
        transitionPanel.anchoredPosition = new Vector2(toX, 0f);
    }

    private void PlacePanelOffRight()
    {
        if (transitionPanel != null)
            transitionPanel.anchoredPosition = new Vector2(screenWidth, 0f);
    }
}
