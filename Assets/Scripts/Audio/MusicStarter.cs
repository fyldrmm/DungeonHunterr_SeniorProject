using UnityEngine;

public class MusicStarter : MonoBehaviour
{
    public AudioClip musicToPlay;

    void Start()
    {
        if (MusicManager.Instance != null && musicToPlay != null)
        {
            MusicManager.Instance.PlayMusic(musicToPlay);
        }
    }
}