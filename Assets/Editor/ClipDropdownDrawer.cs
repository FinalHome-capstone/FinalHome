using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ClipDropdownAttribute))]
public class ClipDropdownDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.ObjectReference)
        {
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        EditorGUI.BeginProperty(position, label, property);

        var popup = new Rect(position.x, position.y, position.width - 26f, position.height);
        var play = new Rect(position.xMax - 24f, position.y, 24f, position.height);

        ClipChoices.Draw(popup, property, label);

        if (GUI.Button(play, "\u25B6"))
            ClipChoices.Preview(property.objectReferenceValue as AudioClip);

        EditorGUI.EndProperty();
    }
}
