using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class ClipChoices
{
    static AudioClip[] clips;
    static string[] options;

    [InitializeOnLoadMethod]
    static void Init() => EditorApplication.projectChanged += () => clips = null;

    static void Load()
    {
        if (clips != null) return;

        var found = new List<AudioClip>();
        foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets" }))
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid));
            if (clip != null) found.Add(clip);
        }

        found.Sort((a, b) => string.Compare(AssetDatabase.GetAssetPath(a), AssetDatabase.GetAssetPath(b), StringComparison.OrdinalIgnoreCase));

        clips = found.ToArray();
        options = new string[clips.Length + 1];
        options[0] = "None";

        for (int i = 0; i < clips.Length; i++)
            options[i + 1] = AssetDatabase.GetAssetPath(clips[i]).Replace("Assets/", "");
    }

    public static void Draw(Rect rect, SerializedProperty clipProperty, GUIContent label)
    {
        Load();

        int index = Array.IndexOf(clips, clipProperty.objectReferenceValue as AudioClip) + 1;

        EditorGUI.BeginChangeCheck();
        int chosen = label == null
            ? EditorGUI.Popup(rect, index, options)
            : EditorGUI.Popup(rect, label.text, index, options);

        if (EditorGUI.EndChangeCheck())
            clipProperty.objectReferenceValue = chosen == 0 ? null : clips[chosen - 1];
    }

    public static void Preview(AudioClip clip)
    {
        if (clip == null) return;

        var util = typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil");
        var stop = util?.GetMethod("StopAllPreviewClips", BindingFlags.Static | BindingFlags.Public);
        var play = util?.GetMethod("PlayPreviewClip", BindingFlags.Static | BindingFlags.Public, null,
            new[] { typeof(AudioClip), typeof(int), typeof(bool) }, null);

        stop?.Invoke(null, null);
        play?.Invoke(null, new object[] { clip, 0, false });
    }
}
