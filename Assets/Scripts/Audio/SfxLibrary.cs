using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SfxLibrary", menuName = "Audio/Sfx Library")]
public class SfxLibrary : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 2f)] public float volume = 1f;
    }

    public Entry[] entries;

    public Entry Find(string name)
    {
        if (entries == null) return null;

        foreach (var entry in entries)
            if (entry.name == name) return entry;

        return null;
    }
}
