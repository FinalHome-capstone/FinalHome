using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class InventoryOverlay : MonoBehaviour
{
    [SerializeField] int slotCount = 20;

    public SlotSelection Slots { get; private set; }
    public bool IsOpen { get; private set; }

    VisualElement inventoryOverlay;
    CraftingPanel crafting;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        inventoryOverlay = root.Q("inventory-overlay");
        crafting = GetComponent<CraftingPanel>();

        Slots = new SlotSelection(root.Q("inventory-grid"), slotCount);
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Tab)) return;

        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        IsOpen = true;
        if (crafting != null) crafting.Close();

        inventoryOverlay.style.display = DisplayStyle.Flex;
    }

    public void Close()
    {
        IsOpen = false;
        inventoryOverlay.style.display = DisplayStyle.None;
    }
}
