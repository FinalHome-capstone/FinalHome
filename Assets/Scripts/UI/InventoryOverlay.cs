using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class InventoryOverlay : MonoBehaviour
{
    [SerializeField] int slotCount = 20;

    /// <summary>Which inventory slot is selected. Subscribe to Slots.OnSelectionChanged.</summary>
    public SlotSelection Slots { get; private set; }

    VisualElement inventoryOverlay;
    VisualElement inventoryView;
    VisualElement craftingView;
    Button inventoryTab;
    Button craftingTab;
    bool isOpen;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        inventoryOverlay = root.Q("inventory-overlay");
        inventoryView = root.Q("inventory-view");
        craftingView = root.Q("crafting-view");
        inventoryTab = root.Q<Button>("inventory-tab");
        craftingTab = root.Q<Button>("crafting-tab");

        Slots = new SlotSelection(root.Q("inventory-grid"), slotCount);

        inventoryTab.clicked += () => ShowCraftingTab(false);
        craftingTab.clicked += () => ShowCraftingTab(true);
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Tab)) return;

        isOpen = !isOpen;
        inventoryOverlay.style.display = isOpen ? DisplayStyle.Flex : DisplayStyle.None;
    }

    void ShowCraftingTab(bool crafting)
    {
        inventoryView.style.display = crafting ? DisplayStyle.None : DisplayStyle.Flex;
        craftingView.style.display = crafting ? DisplayStyle.Flex : DisplayStyle.None;

        inventoryTab.EnableInClassList("selected", !crafting);
        craftingTab.EnableInClassList("selected", crafting);
    }
}
