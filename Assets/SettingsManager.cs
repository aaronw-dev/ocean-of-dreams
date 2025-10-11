using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    private void Start()
    {
        if (masterSlider != null)
            masterSlider.value = PlayerPrefs.GetFloat("mastervol", 1f);
        if (musicSlider != null)
            musicSlider.value = PlayerPrefs.GetFloat("musicvol", 1f);
        if (sfxSlider != null)
            sfxSlider.value = PlayerPrefs.GetFloat("sfxvol", 1f);

        string[] mixergroups = new[] { "master", "music", "sfx" };
        foreach (string group in mixergroups)
            mixer.SetFloat(group, VolumeToDecibel(PlayerPrefs.GetFloat(group)));
        Debug.Log(VolumeToDecibel(1));
        Debug.Log(VolumeToDecibel(0));
    }

    public void TogglePreference(string key)
    {
        int current = PlayerPrefs.GetInt(key, 0);
        int toggled = current == 0 ? 1 : 0;
        PlayerPrefs.SetInt(key, toggled);
        PlayerPrefs.Save();
    }
    public void SetPreference(string key, bool value)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetPreference(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }

    public void SetPreference(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();
    }

    public void SetPreference(string key, string value)
    {
        PlayerPrefs.SetString(key, value);
        PlayerPrefs.Save();
    }
    public float VolumeToDecibel(float volume)
    {
        if (volume <= 0.0001f)
            return -80f;
        return 20f * Mathf.Log10(volume);
    }
    public void SetMasterVolume(float volume)
    {
        mixer.SetFloat("master", VolumeToDecibel(volume));
        SetPreference("mastervol", volume);
    }
    public void SetMusicVolume(float volume)
    {
        mixer.SetFloat("music", VolumeToDecibel(volume));
        SetPreference("musicvol", volume);
    }
    public void SetSFXVolume(float volume)
    {
        mixer.SetFloat("sfx", VolumeToDecibel(volume));
        SetPreference("sfxvol", volume);
    }
}
