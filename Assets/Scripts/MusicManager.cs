using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Music Tracks")]
    [SerializeField] private AudioClip track1;
    [SerializeField] private AudioClip track2;
    [SerializeField] private AudioClip track3;

    [Header("Music Settings")]
    [SerializeField] private float volume = 0.5f;
    [SerializeField] private bool playOnAwake = true;
    [SerializeField] private int defaultTrackIndex = 0;

    private AudioSource audioSource;
    private int currentTrackIndex = 0;
    private const string TRACK_INDEX_KEY = "SelectedTrackIndex";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        InitializeAudioSource();
    }

    private void Start()
    {
        if (playOnAwake && !audioSource.isPlaying)
        {
            PlayMusic();
        }
    }

    private void InitializeAudioSource()
    {
        if (audioSource == null) return;

        audioSource.loop = true;
        audioSource.playOnAwake = false;
        volume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        audioSource.volume = volume;

        currentTrackIndex = PlayerPrefs.GetInt(TRACK_INDEX_KEY, defaultTrackIndex);
        LoadTrackByIndex(currentTrackIndex);
    }

    public void SelectTrack(int trackIndex)
    {
        if (trackIndex < 0 || trackIndex > 2)
        {
            Debug.LogWarning("Invalid track index: " + trackIndex);
            return;
        }

        AudioClip selectedClip = GetTrackByIndex(trackIndex);

        if (selectedClip == null)
        {
            Debug.LogWarning("Track " + (trackIndex + 1) + " is not assigned!");
            return;
        }

        currentTrackIndex = trackIndex;
        PlayerPrefs.SetInt(TRACK_INDEX_KEY, currentTrackIndex);
        PlayerPrefs.Save();

        bool wasPlaying = audioSource.isPlaying;

        audioSource.clip = selectedClip;

        if (wasPlaying || playOnAwake)
        {
            audioSource.Play();
        }

        Debug.Log("Switched to Track " + (trackIndex + 1));
    }

    private AudioClip GetTrackByIndex(int index)
    {
        switch (index)
        {
            case 0: return track1;
            case 1: return track2;
            case 2: return track3;
            default: return null;
        }
    }

    private void LoadTrackByIndex(int index)
    {
        AudioClip clip = GetTrackByIndex(index);
        if (clip != null)
        {
            audioSource.clip = clip;
        }
        else if (track1 != null)
        {
            audioSource.clip = track1;
            currentTrackIndex = 0;
        }
    }

    public void PlayMusic()
    {
        if (audioSource != null && audioSource.clip != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void StopMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    public void PauseMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    public void UnpauseMusic()
    {
        if (audioSource != null)
        {
            audioSource.UnPause();
        }
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    public float GetVolume()
    {
        return volume;
    }

    public int GetCurrentTrackIndex()
    {
        return currentTrackIndex;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
