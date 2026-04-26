using UnityEngine;

/// <summary>
/// Detects when the Player enters the end portal and loads the next level
/// via GameSceneManager. Uses the singleton Instance so no Inspector wiring is needed.
/// </summary>
public class EndPortal : MonoBehaviour
{
    private const string PlayerTag = "Player";

    public string sceneName;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag(PlayerTag)) return;

        if (GameSceneManager.Instance == null)
        {
            Debug.LogWarning("EndPortal: GameSceneManager instance not found in scene.", this);
            return;
        }

        hasTriggered = true;

        Debug.Log("Reached End Portal");
        SoundManager.Instance?.PlayPortalSound();
        GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<SpriteRenderer>().enabled = false;
        GameSceneManager.Instance.LoadScene(sceneName);
    }
}
