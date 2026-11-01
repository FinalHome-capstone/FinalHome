using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class InventoryOverlay : MonoBehaviour
{
    // logic - slots are empty and nothing adds items yet - mining pickups and crafting need to add them here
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
        if (Keyboard.current == null || !Keyboard.current.tabKey.wasPressedThisFrame) return;

        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        IsOpen = true;
        if (crafting != null) crafting.Close();

        AudioManager.Instance.PlaySfx("ZipperOpen");

        PanelTransition.Show(inventoryOverlay);
    }

    public void Close()
    {
        if (IsOpen) AudioManager.Instance.PlaySfx("ZipperClose");

        IsOpen = false;
        PanelTransition.Hide(inventoryOverlay);
    }
}
