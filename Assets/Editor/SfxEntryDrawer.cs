using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SfxLibrary.Entry))]
public class SfxEntryDrawer : PropertyDrawer
{
    const float NameWidth = 120f;
    const float VolumeWidth = 120f;
    const float PlayWidth = 24f;
    const float Gap = 4f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        int indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 0;

        var name = property.FindPropertyRelative("name");
        var clip = property.FindPropertyRelative("clip");
        var volume = property.FindPropertyRelative("volume");

        float height = EditorGUIUtility.singleLineHeight;
        float x = position.x;

        EditorGUI.LabelField(new Rect(x, position.y, NameWidth, height), name.stringValue);
        x += NameWidth + Gap;

        float popupWidth = position.xMax - x - VolumeWidth - PlayWidth - Gap * 2f;
        ClipChoices.Draw(new Rect(x, position.y, popupWidth, height), clip, null);
        x += popupWidth + Gap;

        volume.floatValue = EditorGUI.Slider(new Rect(x, position.y, VolumeWidth, height), volume.floatValue, 0f, 2f);
        x += VolumeWidth + Gap;

        if (GUI.Button(new Rect(x, position.y, PlayWidth, height), "\u25B6"))
            ClipChoices.Preview(clip.objectReferenceValue as AudioClip);

        EditorGUI.indentLevel = indent;
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        => EditorGUIUtility.singleLineHeight;
}
