using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class SlotSelection
{
    const string SelectedClass = "selected";

    readonly List<VisualElement> slots = new();

    public int SelectedIndex { get; private set; }
    public int Count => slots.Count;
    public VisualElement Slot(int index) => slots[index];

    public event Action<int> OnSelectionChanged;

    public SlotSelection(VisualElement container, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var slot = new VisualElement();
            slot.AddToClassList("slot");

            int index = i;
            slot.RegisterCallback<PointerDownEvent>(_ => Select(index));

            container.Add(slot);
            slots.Add(slot);
        }

        if (slots.Count > 0)
            slots[0].AddToClassList(SelectedClass);
    }

    public void Select(int index)
    {
        if (slots.Count == 0) return;

        int wrapped = ((index % slots.Count) + slots.Count) % slots.Count;
        if (wrapped == SelectedIndex) return;

        slots[SelectedIndex].RemoveFromClassList(SelectedClass);
        SelectedIndex = wrapped;
        slots[SelectedIndex].AddToClassList(SelectedClass);

        OnSelectionChanged?.Invoke(SelectedIndex);
    }

    public void Step(int delta) => Select(SelectedIndex + delta);
}
