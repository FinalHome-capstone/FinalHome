using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class HotbarController : MonoBehaviour
{
    [SerializeField] int slotCount = 3;

    [Header("Hotbar Icons")]
    [SerializeField] private Texture2D pickaxeIcon;
    [SerializeField] private Texture2D gunIcon;
    [SerializeField] private Texture2D emptyIcon;

    public SlotSelection Slots { get; private set; }

    void OnEnable()
    {
        var hotbar = GetComponent<UIDocument>().rootVisualElement.Q("hotbar");
        Slots = new SlotSelection(hotbar, slotCount);

        SetSlotIcons();
    }

    private void SetSlotIcons()
    {
        // Slot 0 -> key 1 -> Mine
        SetIcon(0, pickaxeIcon);

        // Slot 1 -> key 2 -> Shoot
        SetIcon(1, gunIcon);

        // Slot 2 -> key 3 -> Empty / Idle
        SetIcon(2, emptyIcon);
    }

    private void SetIcon(int slotIndex, Texture2D icon)
    {
        if (Slots == null) return;
        if (slotIndex < 0 || slotIndex >= Slots.Count) return;
        if (icon == null) return;

        VisualElement slot = Slots.Slot(slotIndex);

        slot.style.backgroundImage = new StyleBackground(icon);
        slot.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
    }

    void Update()
    {
        float scroll = Input.mouseScrollDelta.y;

        if (scroll != 0f)
        {
            Slots.Step(scroll > 0f ? -1 : 1);
        }
    }
}
