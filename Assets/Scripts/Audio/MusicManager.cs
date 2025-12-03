using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    public AudioSource musicSource;

    void Awake()
    {
        // Singleton Pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Kill duplicates
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        // Safety Checks
        if (musicSource == null)
        {
            Debug.LogError("MusicManager: AudioSource is missing");
            return;
        }

        if (clip == null) return;

        // Prevent Restarting the Same Song
        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            return;
        }

        // Play New Song
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
        Debug.Log("MusicManager: Now Playing " + clip.name);
    }
}