using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;   // For sounds
    public AudioSource musicSource; // For looping music

    [Header("UI Clips")]
    public AudioClip buttonClick;
    public AudioClip buttonHover;
    
    [Header("Game Clips")]
    public AudioClip playerShoot;
    public AudioClip enemyHit;
    public AudioClip enemyDie;
    public AudioClip playerDash;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            // PlayOneShot to allow multiple sounds to overlap
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;
        
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayClick()
    {
        PlaySound(buttonClick);
    }
}