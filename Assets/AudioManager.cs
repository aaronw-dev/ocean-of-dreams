using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public AudioSource sfxAudioSource;
    public AudioSource musicAudioSource;
    public static AudioManager global;
    [HideInInspector]
    public float sfxVolume;
    private void Awake()
    {
        if (global != null && global != this)
        {
            Destroy(gameObject);
            return;
        }
        global = this;
        DontDestroyOnLoad(gameObject);
        sfxAudioSource = GetComponent<AudioSource>();
    }
    public void PlayAudioOneShot(AudioClip clip)
    {
        sfxAudioSource.PlayOneShot(clip, sfxVolume);
    }
    public void PlaySoundtrack(AudioClip track)
    {
        if (musicAudioSource.isPlaying)
            musicAudioSource.Stop();
        musicAudioSource.clip = track;
        musicAudioSource.Play();
    }
    public void SetVolume(float volume)
    {
    }
}
