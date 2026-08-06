using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class HotbarController : MonoBehaviour
{
    [SerializeField] int slotCount = 5;

    [Header("Tool Integration")]
    [SerializeField] PlayerToolModeController toolModeController;

    [Header("Hotbar Icons")]
    [SerializeField] private Sprite pickaxeIcon;
    [SerializeField] private Sprite gunIcon;

    [SerializeField]
    PlayerToolMode[] slotModes =
    {
        PlayerToolMode.Mine,   // Slot 1
        PlayerToolMode.Shoot,  // Slot 2
        PlayerToolMode.Empty,  // Slot 3
        PlayerToolMode.Empty,  // Slot 4
        PlayerToolMode.Empty   // Slot 5
    };

    public SlotSelection Slots { get; private set; }

    bool syncingFromToolMode;

    void OnEnable()
    {
        var hotbar = GetComponent<UIDocument>()
            .rootVisualElement.Q("hotbar");

        Slots = new SlotSelection(hotbar, slotCount);

        SetSlotIcon(0, pickaxeIcon);
        SetSlotIcon(1, gunIcon);

        //change the actual tool
        Slots.OnSelectionChanged += HandleSlotSelectionChanged;

        // When the actual tool changes update the hotbar
        PlayerToolModeController.OnModeChanged += HandleToolModeChanged;

        if (TryFindToolModeController())
        {
            HandleToolModeChanged(
                PlayerToolModeController.CurrentMode
            );
        }
    }

    void OnDisable()
    {
        if (Slots != null)
        {
            Slots.OnSelectionChanged -= HandleSlotSelectionChanged;
        }

        PlayerToolModeController.OnModeChanged -= HandleToolModeChanged;
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll != 0f)
        {
            Slots.Step(scroll > 0f ? -1 : 1);
        }
    }

    // Hotbar -> actual player tool
    void HandleSlotSelectionChanged(int slotIndex)
    {
        if (syncingFromToolMode)
            return;

        if (!TryFindToolModeController())
        {
            Debug.LogWarning(
                "Could not find PlayerToolModeController!"
            );
            return;
        }

        toolModeController.SetMode(
            GetModeForSlot(slotIndex)
        );
    }

    // Actual player tool -> hotbar
    void HandleToolModeChanged(PlayerToolMode mode)
    {
        if (Slots == null || Slots.Count == 0)
            return;

        if (GetModeForSlot(Slots.SelectedIndex) == mode)
            return;

        for (int i = 0; i < Slots.Count; i++)
        {
            if (GetModeForSlot(i) != mode)
                continue;

            syncingFromToolMode = true;
            Slots.Select(i);
            syncingFromToolMode = false;

            break;
        }
    }

    void SetSlotIcon(int slotIndex, Sprite sprite)
    {
        if (sprite == null)
            return;

        Image icon = new Image();

        icon.sprite = sprite;
        icon.scaleMode = ScaleMode.ScaleToFit;
        icon.pickingMode = PickingMode.Ignore;

        icon.style.width = Length.Percent(100);
        icon.style.height = Length.Percent(100);

        Slots.Slot(slotIndex).Add(icon);
    }

    PlayerToolMode GetModeForSlot(int slotIndex)
    {
        if (slotModes != null &&
            slotIndex >= 0 &&
            slotIndex < slotModes.Length)
        {
            return slotModes[slotIndex];
        }

        if (slotIndex == 0)
            return PlayerToolMode.Mine;

        if (slotIndex == 1)
            return PlayerToolMode.Shoot;

        return PlayerToolMode.Empty;
    }

    bool TryFindToolModeController()
    {
        if (toolModeController != null)
            return true;

        toolModeController =
            FindFirstObjectByType<PlayerToolModeController>();

        return toolModeController != null;
    }
}