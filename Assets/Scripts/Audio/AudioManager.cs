using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public enum AudioChannel
{
    Master,
    SFX,
    Music,
    Ambient
}

/// <summary>
/// Plays sounds and owns the volume/mute state for each channel.
///
/// Expects an AudioMixer at Assets/Resources/AudioMixer.mixer with an exposed
/// parameter per channel, named "MasterVolume", "SFXVolume", "MusicVolume" and
/// "AmbientVolume", plus a mixer group matching each channel name.
/// </summary>
public class AudioManager : MonoBehaviour
{
    const float MutedDecibels = -80f;

    static AudioManager _instance;

    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var go = new GameObject(nameof(AudioManager));
                _instance = go.AddComponent<AudioManager>();
            }

            return _instance;
        }
    }

    AudioMixer mixer;
    AudioSource musicSource;
    AudioSource ambientSource;
    AudioSource sfxSource;

    readonly Dictionary<AudioChannel, float> volumes = new();
    readonly Dictionary<AudioChannel, bool> mutes = new();

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        mixer = Resources.Load<AudioMixer>("AudioMixer");

        musicSource = CreateSource(AudioChannel.Music, loop: true);
        ambientSource = CreateSource(AudioChannel.Ambient, loop: true);
        sfxSource = CreateSource(AudioChannel.SFX, loop: false);

        foreach (AudioChannel channel in Enum.GetValues(typeof(AudioChannel)))
        {
            volumes[channel] = PlayerPrefs.GetFloat(VolumeKey(channel), 1f);
            mutes[channel] = PlayerPrefs.GetInt(MuteKey(channel), 0) == 1;
            Apply(channel);
        }
    }

    // --- Playback ---

    public void PlayOneShot(AudioClip clip, float volumeScale = 1f)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip, volumeScale);
    }

    /// <summary>
    /// Plays one clip picked at random from the set — for sounds that repeat a
    /// lot, like footsteps or pickaxe hits, so they don't sound identical.
    /// </summary>
    public void PlayRandomOneShot(AudioClip[] clips, float volumeScale = 1f)
    {
        if (clips == null || clips.Length == 0) return;

        // Qualified because this file also uses System, which has its own Random.
        PlayOneShot(clips[UnityEngine.Random.Range(0, clips.Length)], volumeScale);
    }

    public void PlayRandomOneShot(AudioClip[] clips, float minVol = 0.7f, float maxVol  = 1f, float minPitch = 0.9f, float maxPitch = 1.0f)
    {
        // play random sound at random pitch and volume from collection
    }

    public void PlayMusic(AudioClip clip) => PlayLooping(musicSource, clip);

    public void PlayAmbient(AudioClip clip) => PlayLooping(ambientSource, clip);

    public void StopMusic() => musicSource.Stop();

    public void StopAmbient() => ambientSource.Stop();

    static void PlayLooping(AudioSource source, AudioClip clip)
    {
        // Don't restart a track that's already looping.
        if (clip == null || (source.clip == clip && source.isPlaying)) return;

        source.clip = clip;
        source.Play();
    }

    // --- Volume ---

    public float GetVolume(AudioChannel channel) => volumes[channel];

    public bool IsMuted(AudioChannel channel) => mutes[channel];

    public void SetVolume(AudioChannel channel, float volume)
    {
        volumes[channel] = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(VolumeKey(channel), volumes[channel]);
        Apply(channel);
    }

    public void SetMuted(AudioChannel channel, bool muted)
    {
        mutes[channel] = muted;
        PlayerPrefs.SetInt(MuteKey(channel), muted ? 1 : 0);
        Apply(channel);
    }

    // --- Internals ---

    void Apply(AudioChannel channel)
    {
        if (mixer == null) return;

        float volume = mutes[channel] ? 0f : volumes[channel];
        mixer.SetFloat($"{channel}Volume", ToDecibels(volume));
    }

    /// <summary>Mixer volumes are logarithmic, sliders are not.</summary>
    static float ToDecibels(float volume)
    {
        return volume <= 0.0001f ? MutedDecibels : Mathf.Log10(volume) * 20f;
    }

    AudioSource CreateSource(AudioChannel channel, bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;

        if (mixer != null)
        {
            var groups = mixer.FindMatchingGroups(channel.ToString());
            if (groups.Length > 0)
                source.outputAudioMixerGroup = groups[0];
        }

        return source;
    }

    static string VolumeKey(AudioChannel channel) => $"audio.{channel}.volume";

    static string MuteKey(AudioChannel channel) => $"audio.{channel}.muted";
}
