using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public AudioSource sfxAudioSource;
    public AudioSource musicAudioSource;
    public static AudioManager global;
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
    public void PlayAudioOneShot(AudioClip clip, float volume = 1)
    {
        sfxAudioSource.PlayOneShot(clip, volume);
    }
    public void PlaySoundtrack(AudioClip track)
    {
        if (musicAudioSource.isPlaying)
            musicAudioSource.Stop();
        musicAudioSource.clip = track;
        musicAudioSource.Play();
    }
}
