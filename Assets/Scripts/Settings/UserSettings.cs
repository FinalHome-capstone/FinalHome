using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class ChannelSettings
{
    public string channel;
    public float volume = 1f;
    public bool muted;
}

[Serializable]
public class UserSettingsData
{
    public List<ChannelSettings> audio = new();
}

public static class UserSettings
{
    const string FileName = "UserSettings.json";

    static UserSettingsData data;

    public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    public static UserSettingsData Data
    {
        get
        {
            if (data == null) Load();
            return data;
        }
    }

    public static void Load()
    {
        data = null;

        try
        {
            if (File.Exists(FilePath))
                data = JsonUtility.FromJson<UserSettingsData>(File.ReadAllText(FilePath));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Could not read {FilePath}: {e.Message}");
        }

        data ??= new UserSettingsData();
        data.audio ??= new List<ChannelSettings>();
    }

    public static void Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(Data, true));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Could not write {FilePath}: {e.Message}");
        }
    }

    public static ChannelSettings Audio(AudioChannel channel)
    {
        string key = channel.ToString();

        foreach (var entry in Data.audio)
            if (entry.channel == key) return entry;

        var created = new ChannelSettings { channel = key };
        Data.audio.Add(created);
        return created;
    }
}
