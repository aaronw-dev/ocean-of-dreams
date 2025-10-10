using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    private AudioSource audioSource;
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
    }
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public void PlayAudioOneShot(AudioClip clip, float volumeScale = 1)
    {
        audioSource.PlayOneShot(clip, volumeScale);
    }
    public void PlaySoundtrack(AudioClip track)
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
        audioSource.clip = track;
        audioSource.Play();
    }
    public void SetVolume(float volume)
    {
        audioSource.volume = volume;
    }
}
