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
    // logic - slots 3 to 5 are empty - hook them up to inventory items once those exist
    PlayerToolMode[] slotModes =
    {
        PlayerToolMode.Mine,
        PlayerToolMode.Shoot,
        PlayerToolMode.Empty,
        PlayerToolMode.Empty,
        PlayerToolMode.Empty
    };

    public SlotSelection Slots { get; private set; }

    bool syncingFromToolMode;
    Label toolLabel;

    void OnEnable()
    {
        var hotbar = GetComponent<UIDocument>()
            .rootVisualElement.Q("hotbar");

        Slots = new SlotSelection(hotbar, slotCount);

        SetSlotIcon(0, pickaxeIcon);
        SetSlotIcon(1, gunIcon);

        for (int i = 0; i < Slots.Count; i++)
        {
            var key = new Label((i + 1).ToString()) { pickingMode = PickingMode.Ignore };
            key.AddToClassList("slot-key");
            Slots.Slot(i).Add(key);
        }

        toolLabel = GetComponent<UIDocument>().rootVisualElement.Q<Label>("hotbar-label");
        UpdateToolLabel();

        Slots.OnSelectionChanged += HandleSlotSelectionChanged;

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
        if (Slots == null || GameMenus.BlocksGameplay)
            return;

        SelectFromNumberKeys();

        if (Mouse.current == null)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll != 0f)
        {
            StepToFilledSlot(scroll > 0f ? -1 : 1);
        }
    }

    void SelectFromNumberKeys()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        int keyCount = Mathf.Min(Slots.Count, 9);

        for (int i = 0; i < keyCount; i++)
        {
            if (!keyboard[Key.Digit1 + i].wasPressedThisFrame)
                continue;

            if (i != Slots.SelectedIndex)
            {
                Slots.Select(i);
            }

            return;
        }
    }

    void StepToFilledSlot(int direction)
    {
        for (int i = 1; i <= Slots.Count; i++)
        {
            int candidate = Slots.SelectedIndex + direction * i;
            int wrapped = ((candidate % Slots.Count) + Slots.Count) % Slots.Count;

            if (GetModeForSlot(wrapped) == PlayerToolMode.Empty)
                continue;

            Slots.Select(wrapped);
            return;
        }
    }

    void HandleSlotSelectionChanged(int slotIndex)
    {
        UpdateToolLabel();

        if (syncingFromToolMode)
            return;

        AudioManager.Play(Sound.HotbarSwitch);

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

    void UpdateToolLabel()
    {
        if (toolLabel == null || Slots == null) return;

        toolLabel.text = GetModeForSlot(Slots.SelectedIndex) switch
        {
            PlayerToolMode.Mine => "Pickaxe",
            PlayerToolMode.Shoot => "Gun",
            _ => string.Empty
        };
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
            FindAnyObjectByType<PlayerToolModeController>();

        return toolModeController != null;
    }
}