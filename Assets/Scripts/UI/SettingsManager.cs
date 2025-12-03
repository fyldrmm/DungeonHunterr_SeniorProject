using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Audio")]
    public AudioMixer mainMixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("UI")]
    public GameObject optionsPanel;

    void Start()
    {
        float musicVol = PlayerPrefs.GetFloat("MusicVol", 1f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVol", 1f);

        // Update UI
        if (musicSlider) musicSlider.value = musicVol;
        if (sfxSlider) sfxSlider.value = sfxVol;

        // Apply to Mixer
        SetMusicVolume(musicVol);
        SetSFXVolume(sfxVol);
        
        // Hide panel at start
        if (optionsPanel) optionsPanel.SetActive(false);
    }

    public void ToggleOptions()
    {
        if (optionsPanel) optionsPanel.SetActive(!optionsPanel.activeSelf);
    }

    public void SetMusicVolume(float value)
    {
        // Decibel logic
        float dB = Mathf.Log10(value) * 20;
        mainMixer.SetFloat("MusicVol", dB);
        
        // Save for next time
        PlayerPrefs.SetFloat("MusicVol", value);
    }

    public void SetSFXVolume(float value)
    {  
        float dB = Mathf.Log10(value) * 20;
        mainMixer.SetFloat("SFXVol", dB);
        PlayerPrefs.SetFloat("SFXVol", value);
    }
}