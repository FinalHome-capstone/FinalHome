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

public enum Sound
{
    Jump,
    Land,
    Footstep,
    PlayerDamage,
    Pew,
    Dig,
    Stone,
    EnemyHit,
    SlimeStep,
    Building,
    Error,
    HotbarSwitch,
    ToolsOpen,
    ToolsClose,
    ZipperOpen,
    ZipperClose,
    ShipImpact,
    Thunder,
    RainLoop,
    RumbleLoop,
    WindLoop,
    Ambience,
    Music,
    Victory,
    GameOver,
    RoomBuilt,
    RoomRepaired
}

[Serializable]
public struct SoundEntry
{
    public string name;
    public Sound sound;
    public AudioClip[] clips;
    [Range(0f, 1f)] public float minVolume;
    [Range(0f, 1f)] public float maxVolume;
    [Range(0.5f, 2f)] public float minPitch;
    [Range(0.5f, 2f)] public float maxPitch;
}

[DefaultExecutionOrder(-1000)]
public class AudioManager : MonoBehaviour
{
    const float MutedDecibels = -80f;
    const float WeatherFadeSeconds = 1.5f;
    const float ThunderMinDelay = 6f;
    const float ThunderMaxDelay = 14f;
    const float SaveDelaySeconds = 0.5f;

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

    [SerializeField] AudioMixer mixer;
    [SerializeField, Min(1)] int voiceCount = 8;
    [SerializeField] SoundEntry[] sounds;

    AudioSource[] voices;
    AudioSource oneShotSource;
    AudioSource musicSource;
    AudioSource ambientSource;
    AudioSource weatherSource;
    int nextVoice;
    string weather;
    Sound? wantedWeatherLoop;
    Sound? playingWeatherLoop;
    float nextThunderTime;
    float saveAt = -1f;

    readonly Dictionary<AudioChannel, float> volumes = new();
    readonly Dictionary<AudioChannel, bool> mutes = new();
    readonly Dictionary<Sound, int> lookup = new();

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        if (mixer == null)
            mixer = Resources.Load<AudioMixer>("AudioMixer");

        BuildLookup();

        musicSource = CreateSource(AudioChannel.Music, loop: true);
        ambientSource = CreateSource(AudioChannel.Ambient, loop: true);
        weatherSource = CreateSource(AudioChannel.Ambient, loop: true);
        oneShotSource = CreateSource(AudioChannel.SFX, loop: false);

        voices = new AudioSource[Mathf.Max(1, voiceCount)];
        for (int i = 0; i < voices.Length; i++)
            voices[i] = CreateSource(AudioChannel.SFX, loop: false);

        UserSettings.Load();

        foreach (AudioChannel channel in Enum.GetValues(typeof(AudioChannel)))
        {
            var saved = UserSettings.Audio(channel);
            volumes[channel] = Mathf.Clamp01(saved.volume);
            mutes[channel] = saved.muted;
        }

        ApplyAll();
    }

    void Start()
    {
        ApplyAll();
    }

    void OnValidate()
    {
        if (sounds == null) return;

        for (int i = 0; i < sounds.Length; i++)
        {
            var entry = sounds[i];
            entry.name = entry.sound.ToString();

            if (entry.maxPitch <= 0f)
            {
                entry.minVolume = 1f;
                entry.maxVolume = 1f;
                entry.minPitch = 1f;
                entry.maxPitch = 1f;
            }

            sounds[i] = entry;
        }

        if (Application.isPlaying) RebuildIndex();
    }

    void OnApplicationQuit()
    {
        if (saveAt >= 0f) SaveSettings();
    }

    void Update()
    {
        if (saveAt >= 0f && Time.unscaledTime >= saveAt) SaveSettings();

        UpdateWeatherLoop();

        if (weather == "Lightning" && Time.time >= nextThunderTime)
        {
            nextThunderTime = Time.time + UnityEngine.Random.Range(ThunderMinDelay, ThunderMaxDelay);
            PlayEntry(Sound.Thunder, 1f);
        }
    }

    void RebuildIndex()
    {
        lookup.Clear();

        if (sounds == null) return;

        for (int i = 0; i < sounds.Length; i++)
        {
            if (lookup.ContainsKey(sounds[i].sound))
                Debug.LogWarning($"AudioManager has more than one entry for {sounds[i].sound}. The first one is used.");
            else
                lookup[sounds[i].sound] = i;
        }
    }

    void BuildLookup()
    {
        RebuildIndex();

        var missing = new List<string>();
        foreach (Sound sound in Enum.GetValues(typeof(Sound)))
            if (!TryGetEntry(sound, out _)) missing.Add(sound.ToString());

        if (missing.Count > 0)
            Debug.LogWarning("AudioManager has no clips for: " + string.Join(", ", missing));
    }

    bool TryGetEntry(Sound sound, out SoundEntry entry)
    {
        entry = default;

        if (!lookup.TryGetValue(sound, out int index) || sounds == null || index >= sounds.Length)
            return false;

        entry = sounds[index];
        return entry.clips != null && entry.clips.Length > 0;
    }

    public static void Play(Sound sound, float volumeScale = 1f) => Instance.PlayEntry(sound, volumeScale);

    public static void PlayMusic(Sound sound) => Instance.StartLoop(Instance.musicSource, sound);

    public static void PlayAmbient(Sound sound) => Instance.StartLoop(Instance.ambientSource, sound);

    public void StopMusic() => musicSource.Stop();

    public void StopAmbient() => ambientSource.Stop();

    public void PlayOneShot(AudioClip clip, float volumeScale = 1f)
    {
        if (clip != null)
            oneShotSource.PlayOneShot(clip, volumeScale);
    }

    void PlayEntry(Sound sound, float volumeScale)
    {
        if (!TryGetEntry(sound, out var entry)) return;

        var clip = entry.clips[UnityEngine.Random.Range(0, entry.clips.Length)];
        if (clip == null) return;

        var voice = voices[nextVoice];
        nextVoice = (nextVoice + 1) % voices.Length;

        voice.clip = clip;
        voice.volume = Mathf.Clamp01(UnityEngine.Random.Range(entry.minVolume, entry.maxVolume) * volumeScale);
        voice.pitch = UnityEngine.Random.Range(entry.minPitch, entry.maxPitch);
        voice.Play();
    }

    void StartLoop(AudioSource source, Sound sound)
    {
        if (!TryGetEntry(sound, out var entry)) return;

        var clip = entry.clips[0];
        if (clip == null) return;

        source.volume = entry.maxVolume;

        if (source.clip == clip && source.isPlaying) return;

        source.clip = clip;
        source.Play();
    }

    public void SetWeather(string storm)
    {
        if (storm == weather) return;

        weather = storm;
        nextThunderTime = Time.time + UnityEngine.Random.Range(ThunderMinDelay, ThunderMaxDelay);

        wantedWeatherLoop = storm switch
        {
            "Lightning" => Sound.RainLoop,
            "Fog" => Sound.RumbleLoop,
            "Wind" => Sound.WindLoop,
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

            if (playingWeatherLoop.HasValue && TryGetEntry(playingWeatherLoop.Value, out var entry))
            {
                weatherSource.clip = entry.clips[0];
                weatherSource.Play();
            }
        }
        else if (playingWeatherLoop.HasValue && TryGetEntry(playingWeatherLoop.Value, out var entry))
        {
            weatherSource.volume = Mathf.MoveTowards(weatherSource.volume, entry.maxVolume, step);
        }
    }

    public float GetVolume(AudioChannel channel) => volumes[channel];

    public bool IsMuted(AudioChannel channel) => mutes[channel];

    public void SetVolume(AudioChannel channel, float volume)
    {
        volumes[channel] = Mathf.Clamp01(volume);
        UserSettings.Audio(channel).volume = volumes[channel];
        Apply(channel);
        QueueSave();
    }

    public void SetMuted(AudioChannel channel, bool muted)
    {
        mutes[channel] = muted;
        UserSettings.Audio(channel).muted = muted;
        Apply(channel);
        QueueSave();
    }

    void QueueSave() => saveAt = Time.unscaledTime + SaveDelaySeconds;

    void SaveSettings()
    {
        saveAt = -1f;
        UserSettings.Save();
    }

    void ApplyAll()
    {
        foreach (AudioChannel channel in Enum.GetValues(typeof(AudioChannel)))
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
}
