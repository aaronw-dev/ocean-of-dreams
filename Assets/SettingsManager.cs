using UnityEngine;

public class SettingsManager : MonoBehaviour
{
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
}
