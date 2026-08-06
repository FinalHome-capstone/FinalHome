using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Hooks for the crafting tab. Nothing crafts yet — put item visuals into the
/// slots with InputA.Add(...) / Output.Add(...) and act on OnCraftRequested.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class CraftingPanel : MonoBehaviour
{
    public VisualElement InputA { get; private set; }
    public VisualElement InputB { get; private set; }
    public VisualElement Output { get; private set; }

    public event Action OnCraftRequested;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        InputA = root.Q("craft-input-a");
        InputB = root.Q("craft-input-b");
        Output = root.Q("craft-output");

        root.Q<Button>("craft-button").clicked += () => OnCraftRequested?.Invoke();
    }
}
