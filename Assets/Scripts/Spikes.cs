using UnityEngine;

public class Spikes : MonoBehaviour
{
    private const string PlayerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(PlayerTag)) return;

        if (GameSceneManager.Instance == null)
        {
            Debug.LogWarning("Spikes: GameSceneManager instance not found in scene.", this);
            return;
        }

        Debug.Log("Hit Spikes");
        SoundManager.Instance?.PlayDeathSound(); // <-- ADD THIS

        GameSceneManager.Instance.ReloadCurrentScene();
    }
}
