using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class VolumeSettingsPanel : MonoBehaviour
{
    void OnEnable()
    {
        var container = GetComponent<UIDocument>().rootVisualElement.Q("volume-controls");
        if (container == null) return;

        container.Clear();

        foreach (AudioChannel channel in Enum.GetValues(typeof(AudioChannel)))
            new VolumeRow(container, channel);
    }
}
