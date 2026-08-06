using UnityEngine;

public class HotbarToolBinder : MonoBehaviour
{
    [SerializeField] private HotbarController hotbarController;
    [SerializeField] private PlayerToolModeController toolModeController;

    private bool isChangingFromCode;

    private void Start()
    {
        if (hotbarController == null)
        {
            hotbarController = FindObjectOfType<HotbarController>();
        }

        if (toolModeController == null)
        {
            toolModeController = FindObjectOfType<PlayerToolModeController>();
        }

        if (hotbarController == null || toolModeController == null)
        {
            Debug.LogWarning("HotbarToolBinder missing HotbarController or PlayerToolModeController.");
            return;
        }

        hotbarController.Slots.OnSelectionChanged += OnHotbarSlotChanged;
        toolModeController.OnModeChanged += OnToolModeChanged;

        OnToolModeChanged(PlayerToolModeController.CurrentMode);
    }

    private void OnDestroy()
    {
        if (hotbarController != null && hotbarController.Slots != null)
        {
            hotbarController.Slots.OnSelectionChanged -= OnHotbarSlotChanged;
        }

        if (toolModeController != null)
        {
            toolModeController.OnModeChanged -= OnToolModeChanged;
        }
    }

    private void OnHotbarSlotChanged(int slotIndex)
    {
        if (isChangingFromCode) return;

        if (toolModeController == null) return;

        if (slotIndex == 0)
        {
            toolModeController.SetMode(PlayerToolMode.Mine);
        }
        else if (slotIndex == 1)
        {
            toolModeController.SetMode(PlayerToolMode.Shoot);
        }
        else if (slotIndex == 2)
        {
            toolModeController.SetMode(PlayerToolMode.Empty);
        }
    }

    private void OnToolModeChanged(PlayerToolMode mode)
    {
        if (hotbarController == null || hotbarController.Slots == null) return;

        int slotIndex = 0;

        if (mode == PlayerToolMode.Mine)
        {
            slotIndex = 0;
        }
        else if (mode == PlayerToolMode.Shoot)
        {
            slotIndex = 1;
        }
        else if (mode == PlayerToolMode.Empty)
        {
            slotIndex = 2;
        }

        isChangingFromCode = true;
        hotbarController.Slots.Select(slotIndex);
        isChangingFromCode = false;
    }
}
