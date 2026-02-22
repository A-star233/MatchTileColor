using UnityEngine;
using UnityEngine.UI;

public class MainMenuOptionsUI : MonoBehaviour
{
    public Slider volumeSlider;
    public Slider SFXSlider;

    void OnEnable()
    {
        // Jab bhi main menu wapas aaye ya panel open ho
        if (AudioManager.instance != null)
        {
            volumeSlider.value = AudioManager.instance.musicSource.volume;
            SFXSlider.value = AudioManager.instance.sfxSource.volume;
        }
    }

    public void OnVolumeChange(float value)
    {
        AudioManager.instance.SetMusicVolume(value);
    }

    public void OnSFXVolumeChange(float value)
    {
        AudioManager.instance.SetSFXVolume(value);
    }

    public void MuteOn()
    {
        AudioManager.instance.ToggleMusic(false);
    }

    public void MuteOff()
    {
        AudioManager.instance.ToggleMusic(true);
    }
     public void PlayClickSound()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlayClick();
    }
}
