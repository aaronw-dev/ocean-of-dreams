using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

enum ShadowSetting
{
    LOW,
    MEDIUM,
    HIGH,
    ULTRAHIGH
}
public class SettingsManager : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;
    public Slider envSlider;
    public TMP_Dropdown shadowDropdown;
    public Toggle fullScreen;
    private void Start()
    {
        if (masterSlider != null)
            masterSlider.value = PlayerPrefs.GetFloat("mastervol", 1f);
        if (musicSlider != null)
            musicSlider.value = PlayerPrefs.GetFloat("musicvol", 1f);
        if (sfxSlider != null)
            sfxSlider.value = PlayerPrefs.GetFloat("sfxvol", 1f);
        if (envSlider != null)
            envSlider.value = PlayerPrefs.GetFloat("envvol", 1f);

        string[] mixergroups = new[] { "master", "music", "sfx", "env" };
        foreach (string group in mixergroups)
        {
            float volume = PlayerPrefs.GetFloat(group + "vol", 1f);
            mixer.SetFloat(group, VolumeToDecibel(volume));
        }
        if (shadowDropdown != null)
            shadowDropdown.value = PlayerPrefs.GetInt("shadowsetting", 2);
        SetShadow(PlayerPrefs.GetInt("shadowsetting", 2));
        bool shouldBeFS = PlayerPrefs.GetInt("fullscreen", 1) == 1 ? true : false;
        if (fullScreen != null)
            fullScreen.isOn = shouldBeFS;
        SetFullscreen(shouldBeFS);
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
    public void SetEnvironmentVolume(float volume)
    {
        mixer.SetFloat("env", VolumeToDecibel(volume));
        SetPreference("envvol", volume);
    }
    public void SetShadow(int index)
    {
        ShadowSetting shadows = (ShadowSetting)index;
        UniversalRenderPipelineAsset urp = (UniversalRenderPipelineAsset)GraphicsSettings.defaultRenderPipeline;
        switch (shadows)
        {
            case ShadowSetting.LOW:
                {
                    urp.mainLightShadowmapResolution = 512;
                    break;
                }
            case ShadowSetting.MEDIUM:
                {
                    urp.mainLightShadowmapResolution = 1024;
                    break;
                }
            case ShadowSetting.HIGH:
                {
                    urp.mainLightShadowmapResolution = 4096;
                    break;
                }
            case ShadowSetting.ULTRAHIGH:
                {
                    urp.mainLightShadowmapResolution = 8192;
                    break;
                }
        }
        SetPreference("shadowsetting", index);
    }
    public void SetFullscreen(bool fullscreen)
    {
        Screen.fullScreen = fullscreen;
        SetPreference("fullscreen", fullscreen);
    }
    public void QuitGame()
    {
        GameEventsManager.global.QuitGame();
    }
    public void LoadScene(string name)
    {
        GameEventsManager.global.LoadScene(name);
    }
}
