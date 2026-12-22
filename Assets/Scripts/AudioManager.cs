using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioMixer mixer;

    public void PlayMusic(AudioClip music, bool loop = true)
    {
        if (music == null)
            return;
        musicSource.clip = music;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null)
            return;
        sfxSource.PlayOneShot(clip);
    }
    public void PlaySFX(AudioClip clip, float pitchModifier)
    {
        if (clip == null)
            return;
        sfxSource.pitch = pitchModifier;
        sfxSource.PlayOneShot(clip);
    }

    public void StopAllMusic()
    {
        musicSource.Stop();
        musicSource.clip = null;
    }

    public void PauseMusic()
    {
        musicSource.Pause();
    }
    public void ResumeMusic()
    {
        musicSource.UnPause();
    }

    public void SetMasterVolume(float value)
    {
        SetVolume("MasterVolume", value);
    }

    public void SetMusicVolume(float value)
    {
        SetVolume("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        SetVolume("SFXVolume", value);
    }

    private void SetVolume(string parameter, float normalizedValue)
    {
        float volume = normalizedValue <= 0.0001f
            ? -80f
            : Mathf.Log10(normalizedValue) * 20f;
        mixer.SetFloat(parameter, volume);
    }

    public float GetNormalizedVolume(string channel)
    {
        float volume;
        mixer.GetFloat(channel, out volume);
        return Mathf.Pow(10, volume / 20);
    }

    private void Update()
    {
        if (sfxSource.isPlaying == false)
            sfxSource.pitch = 1;
    }
}
