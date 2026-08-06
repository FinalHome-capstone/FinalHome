using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Fills every "volume-controls" container in the document with one row per
/// audio channel. Drop this on any UIDocument that has such a container.
/// </summary>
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
