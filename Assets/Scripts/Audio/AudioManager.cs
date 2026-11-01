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

public class AudioManager : MonoBehaviour
{
    const float MutedDecibels = -80f;
    const int SfxVoiceCount = 8;
    const float WeatherFadeSeconds = 1.5f;
    const float ThunderMinDelay = 6f;
    const float ThunderMaxDelay = 14f;

    static readonly string[] thunderSounds = { "Thunder1", "Thunder2", "Thunder3", "Thunder4" };

    static AudioManager _instance;

    public static bool Exists => _instance != null;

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
    AudioSource weatherSource;
    AudioSource[] sfxVoices;
    int nextVoice;
    string weather;
    string wantedWeatherLoop;
    string playingWeatherLoop;
    float nextThunderTime;

    readonly Dictionary<AudioChannel, float> volumes = new();
    readonly Dictionary<AudioChannel, bool> mutes = new();
    readonly Dictionary<string, SfxLibrary.Entry> sfxCache = new();
    SfxLibrary sfxLibrary;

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
        sfxLibrary = Resources.Load<SfxLibrary>("SfxLibrary");

        musicSource = CreateSource(AudioChannel.Music, loop: true);
        ambientSource = CreateSource(AudioChannel.Ambient, loop: true);
        sfxSource = CreateSource(AudioChannel.SFX, loop: false);
        weatherSource = CreateSource(AudioChannel.Ambient, loop: true);

        sfxVoices = new AudioSource[SfxVoiceCount];
        for (int i = 0; i < sfxVoices.Length; i++)
            sfxVoices[i] = CreateSource(AudioChannel.SFX, loop: false);

        foreach (AudioChannel channel in Enum.GetValues(typeof(AudioChannel)))
        {
            volumes[channel] = PlayerPrefs.GetFloat(VolumeKey(channel), 1f);
            mutes[channel] = PlayerPrefs.GetInt(MuteKey(channel), 0) == 1;
            Apply(channel);
        }
    }

    public void PlayOneShot(AudioClip clip, float volumeScale = 1f)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip, volumeScale);
    }

    void Update()
    {
        UpdateWeatherLoop();

        if (weather == "Lightning" && Time.time >= nextThunderTime)
        {
            nextThunderTime = Time.time + UnityEngine.Random.Range(ThunderMinDelay, ThunderMaxDelay);
            PlayRandomSfx(thunderSounds, 0.7f, 1f);
        }
    }

    public void SetWeather(string storm)
    {
        if (storm == weather) return;

        weather = storm;
        nextThunderTime = Time.time + UnityEngine.Random.Range(ThunderMinDelay, ThunderMaxDelay);

        wantedWeatherLoop = storm switch
        {
            "Lightning" => "RainLoop",
            "Fog" => "RumbleLoop",
            "Wind" => "WindLoop",
            _ => null
        };
    }

    void UpdateWeatherLoop()
    {
        float step = Time.unscaledDeltaTime / WeatherFadeSeconds;

        if (playingWeatherLoop != wantedWeatherLoop)
        {
            weatherSource.volume = Mathf.MoveTowards(weatherSource.volume, 0f, step);
            if (weatherSource.volume > 0.001f) return;

            playingWeatherLoop = wantedWeatherLoop;
            weatherSource.Stop();

            if (playingWeatherLoop != null)
            {
                weatherSource.clip = Resolve(playingWeatherLoop).clip;
                weatherSource.Play();
            }
        }
        else if (playingWeatherLoop != null)
        {
            weatherSource.volume = Mathf.MoveTowards(weatherSource.volume, Resolve(playingWeatherLoop).volume, step);
        }
    }

    public void PlayMusicSfx(string name)
    {
        var entry = Resolve(name);
        musicSource.volume = entry.volume;
        PlayMusic(entry.clip);
    }

    public void PlayAmbientSfx(string name)
    {
        var entry = Resolve(name);
        ambientSource.volume = entry.volume;
        PlayAmbient(entry.clip);
    }

    public void PlaySfx(string name, float volumeScale = 1f)
    {
        var entry = Resolve(name);
        PlayOneShot(entry.clip, volumeScale * entry.volume);
    }

    public void PlayRandomSfx(string[] names, float minVolume = 0.8f, float maxVolume = 1f,
        float minPitch = 0.95f, float maxPitch = 1.05f)
    {
        if (names == null || names.Length == 0) return;

        var entry = Resolve(names[UnityEngine.Random.Range(0, names.Length)]);
        if (entry.clip == null) return;

        var voice = sfxVoices[nextVoice];
        nextVoice = (nextVoice + 1) % sfxVoices.Length;

        voice.clip = entry.clip;
        voice.volume = UnityEngine.Random.Range(minVolume, maxVolume) * entry.volume;
        voice.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
        voice.Play();
    }

    SfxLibrary.Entry Resolve(string name)
    {
        if (!sfxCache.TryGetValue(name, out var entry))
        {
            entry = sfxLibrary != null ? sfxLibrary.Find(name) : null;

            if (entry == null)
                entry = new SfxLibrary.Entry { name = name, clip = Resources.Load<AudioClip>("SFX/" + name) };
            else if (entry.clip == null)
                entry.clip = Resources.Load<AudioClip>("SFX/" + name);

            sfxCache[name] = entry;
        }

        return entry;
    }

    public void PlayRandomOneShot(AudioClip[] clips, float minVolume = 0.8f, float maxVolume = 1f,
        float minPitch = 0.9f, float maxPitch = 1.1f)
    {
        if (clips == null || clips.Length == 0) return;

        var clip = clips[UnityEngine.Random.Range(0, clips.Length)];
        if (clip == null) return;

        var voice = sfxVoices[nextVoice];
        nextVoice = (nextVoice + 1) % sfxVoices.Length;

        voice.clip = clip;
        voice.volume = UnityEngine.Random.Range(minVolume, maxVolume);
        voice.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
        voice.Play();
    }

    public void PlayMusic(AudioClip clip) => PlayLooping(musicSource, clip);

    public void PlayAmbient(AudioClip clip) => PlayLooping(ambientSource, clip);

    public void StopMusic() => musicSource.Stop();

    public void StopAmbient() => ambientSource.Stop();

    static void PlayLooping(AudioSource source, AudioClip clip)
    {
        if (clip == null || (source.clip == clip && source.isPlaying)) return;

        source.clip = clip;
        source.Play();
    }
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

    void Apply(AudioChannel channel)
    {
        if (mixer == null) return;

        float volume = mutes[channel] ? 0f : volumes[channel];
        mixer.SetFloat($"{channel}Volume", ToDecibels(volume));
    }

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
