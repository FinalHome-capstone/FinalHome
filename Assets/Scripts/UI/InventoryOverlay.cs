using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class InventoryOverlay : MonoBehaviour
{
    [SerializeField] int slotCount = 20;
    [SerializeField, Min(1)] int columns = 4;
    [Tooltip("Space between rows of slots, in pixels. The item name above each slot sits in this gap.")]
    [SerializeField, Min(0f)] float rowGap = 17f;

    public SlotSelection Slots { get; private set; }

    VisualElement tooltipLayer;
    VisualElement panel;
    ScrollView scroll;
    VisualElement grid;
    PlayerInventory inventory;

    VisualElement tooltip;
    VisualElement tooltipIcon;
    Label tooltipName;
    Label tooltipCount;
    int hoveredSlot = -1;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        tooltipLayer = root.Q("crafting-overlay");
        panel = root.Q("inventory-panel");
        scroll = root.Q<ScrollView>("inventory-scroll");
        grid = root.Q("inventory-grid");

        Slots = new SlotSelection(grid, slotCount);
        for (int i = 0; i < Slots.Count; i++)
        {
            int index = i;
            var slot = Slots.Slot(i);
            slot.style.marginTop = rowGap;
            slot.RegisterCallback<PointerEnterEvent>(_ => ShowTooltip(index));
            slot.RegisterCallback<PointerLeaveEvent>(_ => HideTooltip(index));
        }

        CreateTooltip();
        grid.RegisterCallback<GeometryChangedEvent>(_ => ApplyWidth());
    }

    void ApplyWidth()
    {
        if (Slots == null || Slots.Count == 0) return;

        var slotStyle = Slots.Slot(0).resolvedStyle;
        float pitch = slotStyle.width + slotStyle.marginLeft + slotStyle.marginRight;
        if (float.IsNaN(pitch) || pitch <= 0f) return;

        float gridWidth = pitch * columns;
        if (!Mathf.Approximately(grid.resolvedStyle.width, gridWidth))
            grid.style.width = gridWidth;

        if (panel == null || scroll == null) return;

        var p = panel.resolvedStyle;
        var s = scroll.resolvedStyle;
        float scroller = scroll.verticalScroller != null && scroll.verticalScroller.resolvedStyle.width > 0f
            ? scroll.verticalScroller.resolvedStyle.width
            : 14f;
        float panelWidth = gridWidth + scroller
            + p.borderLeftWidth + p.borderRightWidth + p.paddingLeft + p.paddingRight
            + s.paddingLeft + s.paddingRight;

        if (!Mathf.Approximately(p.width, panelWidth))
            panel.style.width = panelWidth;
    }

    void Start()
    {
        inventory = PlayerInventory.Instance;
        if (inventory == null) return;

        inventory.Changed += FillSlots;
        FillSlots();
    }

    void OnDestroy()
    {
        if (inventory != null) inventory.Changed -= FillSlots;
    }

    public VisualElement SlotFor(ItemDefinition item)
    {
        if (inventory == null || item == null || Slots == null) return null;

        for (int i = 0; i < inventory.Items.Count && i < Slots.Count; i++)
            if (inventory.Items[i] == item) return Slots.Slot(i);

        return null;
    }

    public void HideTooltip()
    {
        hoveredSlot = -1;
        if (tooltip != null) FloatingTooltip.Hide(tooltip);
    }

    void FillSlots()
    {
        var items = inventory.Items;

        for (int i = 0; i < Slots.Count; i++)
        {
            var slot = Slots.Slot(i);
            slot.Clear();

            if (i >= items.Count) continue;

            var item = items[i];

            var label = new Label(item.DisplayName) { pickingMode = PickingMode.Ignore };
            label.AddToClassList("slot-item-label");
            slot.Add(label);

            if (item.Icon != null)
            {
                var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                icon.AddToClassList("slot-item-icon");
                icon.style.backgroundImage = new StyleBackground(item.Icon);
                slot.Add(icon);
            }
            else
            {
                var name = new Label(item.DisplayName) { pickingMode = PickingMode.Ignore };
                name.AddToClassList("slot-item-name");
                slot.Add(name);
            }

            var count = new Label(inventory.CountOf(item).ToString()) { pickingMode = PickingMode.Ignore };
            count.AddToClassList("slot-item-count");
            slot.Add(count);
        }

        if (hoveredSlot >= 0) ShowTooltip(hoveredSlot);
    }

    void CreateTooltip()
    {
        tooltip = new VisualElement { pickingMode = PickingMode.Ignore };
        tooltip.AddToClassList("item-tooltip");

        tooltipIcon = new VisualElement { pickingMode = PickingMode.Ignore };
        tooltipIcon.AddToClassList("item-tooltip-icon");

        var text = new VisualElement { pickingMode = PickingMode.Ignore };
        tooltipName = new Label { pickingMode = PickingMode.Ignore };
        tooltipName.AddToClassList("item-tooltip-name");
        tooltipCount = new Label { pickingMode = PickingMode.Ignore };
        tooltipCount.AddToClassList("item-tooltip-count");
        text.Add(tooltipName);
        text.Add(tooltipCount);

        tooltip.Add(tooltipIcon);
        tooltip.Add(text);
        tooltip.style.display = DisplayStyle.None;

        tooltipLayer.Add(tooltip);
        FloatingTooltip.Attach(tooltip);
    }

    void ShowTooltip(int index)
    {
        hoveredSlot = index;

        if (inventory == null || index >= inventory.Items.Count)
        {
            FloatingTooltip.Hide(tooltip);
            return;
        }

        var item = inventory.Items[index];
        tooltipName.text = item.DisplayName;
        tooltipCount.text = $"Owned: {inventory.CountOf(item)}";
        tooltipIcon.style.backgroundImage = item.Icon != null
            ? new StyleBackground(item.Icon)
            : new StyleBackground(StyleKeyword.None);
        tooltipIcon.style.display = item.Icon != null ? DisplayStyle.Flex : DisplayStyle.None;

        FloatingTooltip.ShowBeside(tooltip, Slots.Slot(index).worldBound);
    }

    void HideTooltip(int index)
    {
        if (hoveredSlot != index) return;

        hoveredSlot = -1;
        FloatingTooltip.Hide(tooltip);
    }
}
