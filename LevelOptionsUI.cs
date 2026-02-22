using UnityEngine;
using UnityEngine.UI;

public class LevelOptionsUI : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;

    void OnEnable()
    {
        if (AudioManager.instance != null)
        {
            musicSlider.value = AudioManager.instance.musicSource.volume;
            sfxSlider.value   = AudioManager.instance.sfxSource.volume;
        }
    }

    public void OnMusicChange(float value)
    {
        AudioManager.instance.SetMusicVolume(value);
    }

    public void OnSFXChange(float value)
    {
        AudioManager.instance.SetSFXVolume(value);
    }

    public void MusicMuteOn()
    {
        AudioManager.instance.ToggleMusic(false);
    }

    public void MusicMuteOff()
    {
        AudioManager.instance.ToggleMusic(true);
    }
}
