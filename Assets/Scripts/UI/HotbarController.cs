using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class HotbarController : MonoBehaviour
{
    [SerializeField] int slotCount = 5;

    /// <summary>Which hotbar slot is active. Subscribe to Slots.OnSelectionChanged.</summary>
    public SlotSelection Slots { get; private set; }

    void OnEnable()
    {
        var hotbar = GetComponent<UIDocument>().rootVisualElement.Q("hotbar");
        Slots = new SlotSelection(hotbar, slotCount);
    }

    void Update()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll != 0f)
            Slots.Step(scroll > 0f ? -1 : 1);
    }
}
