using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ShipOverviewPanel : MonoBehaviour, IGameMenu
{
    const string SelectedClass = "selected";
    const string EmptyClass = "empty";
    const string HeavyClass = "heavy";
    const string MetClass = "met";
    const string MissingClass = "missing";
    const string UnavailableClass = "unavailable";
    const string CompactClass = "compact";
    const float HeavyThreshold = 0.6f;
    const int MaxCellSize = 50;
    const int MinCellSize = 30;
    const int SlotGap = 4;
    const float DashLine = 2f;
    const float DashLength = 6f;
    const float DashGap = 4f;
    const int TooltipWidth = 210;

    [SerializeField] Color ownedRoomTextColor = Color.white;
    [Tooltip("Largest the ship map can get. Cells shrink to fit when the layout has more columns or rows.")]
    [SerializeField] Vector2 maxMapSize = new(700f, 400f);

    int cellSize = MaxCellSize;

    public bool IsOpen { get; private set; }

    VisualElement overlay;
    VisualElement board;
    VisualElement map;
    VisualElement resourceBar;
    Label buildTitle;
    Label buildHint;
    ScrollView buildList;
    Button closeButton;
    Label consoleHint;
    VisualElement repairFill;
    Label repairValue;
    Label launchWarning;
    Button launchButton;

    VisualElement tooltip;
    Label tooltipName;
    Label tooltipDurability;
    VisualElement tooltipCost;
    Button repairButton;

    ShipState ship;
    PlayerInventory inventory;
    GameManager gameManager;

    ShipSlot selected;
    bool consoleInRange;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        overlay = root.Q("ship-overlay");
        board = root.Q("ship-board");
        map = root.Q("ship-map");
        resourceBar = root.Q("ship-resources");
        buildTitle = root.Q<Label>("ship-build-title");
        buildHint = root.Q<Label>("ship-build-hint");
        buildList = root.Q<ScrollView>("ship-build-list");
        consoleHint = root.Q<Label>("ship-hint");
        repairFill = root.Q("ship-repair-fill");
        repairValue = root.Q<Label>("ship-repair-value");
        launchWarning = root.Q<Label>("ship-launch-warning");
        launchButton = root.Q<Button>("ship-launch-button");
        closeButton = root.Q<Button>("ship-close-button");

        CreateTooltip();

        closeButton.clicked += Close;
        launchButton.clicked += Launch;
        board.RegisterCallback<ClickEvent>(_ => Select(null));

        gameManager = GameManager.Instance;
        gameManager.OnStateChanged += HandleStateChanged;
        GameMenus.Register(this);
    }

    void Start()
    {
        ship = ShipState.Instance;
        inventory = PlayerInventory.Instance;

        if (ship != null) ship.Changed += Refresh;
        if (inventory != null) inventory.Changed += Refresh;
    }

    void OnDisable()
    {
        GameMenus.Unregister(this);
        if (closeButton != null) closeButton.clicked -= Close;
        if (launchButton != null) launchButton.clicked -= Launch;
        if (gameManager != null) gameManager.OnStateChanged -= HandleStateChanged;
    }

    void OnDestroy()
    {
        if (ship != null) ship.Changed -= Refresh;
        if (inventory != null) inventory.Changed -= Refresh;
    }

    public void Open()
    {
        if (IsOpen) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;
        if (ship == null || !consoleInRange) return;

        IsOpen = true;
        GameMenus.CloseOthers(this);
        UpdateHint();

        AudioManager.Play(Sound.ToolsOpen);

        selected = null;
        Refresh();
        PanelTransition.Show(overlay);
    }

    public void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        selected = null;
        FloatingTooltip.Hide(tooltip);
        AudioManager.Play(Sound.ToolsClose);
        PanelTransition.Hide(overlay);
        UpdateHint();
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void SetConsoleInRange(bool inRange)
    {
        consoleInRange = inRange;
        if (!inRange) Close();
        UpdateHint();
    }

    public void PlaceConsoleHint(Vector3 worldPosition, float fontSize)
    {
        if (consoleHint == null || consoleHint.panel == null) return;

        var cam = Camera.main;
        if (cam == null) return;

        Vector2 point = RuntimePanelUtils.CameraTransformWorldToPanel(consoleHint.panel, worldPosition, cam);
        consoleHint.style.left = point.x;
        consoleHint.style.top = point.y;
        consoleHint.style.fontSize = fontSize;
    }

    void UpdateHint()
    {
        if (consoleHint == null) return;

        bool show = consoleInRange && !IsOpen && GameManager.Instance.CurrentState == GameState.Playing;
        consoleHint.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void Refresh()
    {
        if (ship == null) return;

        DrawMap();
        DrawTooltip();
        DrawBuildMenu();
        DrawResources();
        DrawLaunchStatus();
    }

    void Select(ShipSlot slot)
    {
        selected = slot == selected ? null : slot;
        Refresh();
    }

    void DrawMap()
    {
        map.Clear();

        int columns = 1;
        int rows = 1;

        foreach (var slot in ship.Slots)
        {
            columns = Mathf.Max(columns, slot.Layout.position.x + slot.Layout.size.x);
            rows = Mathf.Max(rows, slot.Layout.position.y + slot.Layout.size.y);
        }

        int fit = Mathf.FloorToInt(Mathf.Min(maxMapSize.x / columns, maxMapSize.y / rows));
        cellSize = Mathf.Clamp(fit, MinCellSize, MaxCellSize);

        foreach (var slot in ship.Slots)
        {
            if (ship.IsUnlocked(slot)) map.Add(CreateSlot(slot));
        }

        map.style.width = columns * cellSize;
        map.style.height = rows * cellSize;
    }

    VisualElement CreateSlot(ShipSlot slot)
    {
        var layout = slot.Layout;

        var element = new VisualElement { userData = slot };
        element.AddToClassList("room");
        element.AddToClassList("ship-slot");
        element.EnableInClassList(EmptyClass, !slot.IsBuilt);
        element.EnableInClassList(SelectedClass, slot == selected);
        element.EnableInClassList(CompactClass, layout.size.y <= 1);
        element.style.left = layout.position.x * cellSize;
        element.style.top = layout.position.y * cellSize;
        element.style.width = layout.size.x * cellSize - SlotGap;
        element.style.height = layout.size.y * cellSize - SlotGap;

        var content = new VisualElement { pickingMode = PickingMode.Ignore };
        content.AddToClassList("ship-slot-content");

        if (slot.IsBuilt)
        {
            var damage = new VisualElement { pickingMode = PickingMode.Ignore };
            damage.AddToClassList("room-damage");
            damage.EnableInClassList(HeavyClass, slot.Damage >= HeavyThreshold);
            damage.style.height = Length.Percent(slot.Damage * 100f);
            element.Add(damage);

            var name = CreateLabel(slot.DisplayName, "room-name");
            var percent = CreateLabel($"{Percent(slot.Durability)}%", "room-percent");
            name.style.color = ownedRoomTextColor;
            percent.style.color = ownedRoomTextColor;
            content.Add(name);
            content.Add(percent);
        }
        else
        {
            content.Add(CreateLabel("+", "ship-slot-plus"));
            content.Add(CreateLabel(slot.DisplayName, "room-name"));
            element.generateVisualContent += DrawDashedBorder;
        }

        element.Add(content);

        element.RegisterCallback<ClickEvent>(evt =>
        {
            evt.StopPropagation();
            Select(slot);
        });

        return element;
    }

    void CreateTooltip()
    {
        tooltip = new VisualElement();
        tooltip.AddToClassList("ship-tooltip");
        tooltip.RegisterCallback<ClickEvent>(evt => evt.StopPropagation());

        tooltipName = CreateLabel("", "ship-tooltip-name");
        tooltipDurability = CreateLabel("", "ship-tooltip-durability");
        tooltipCost = new VisualElement();
        tooltipCost.AddToClassList("ship-tooltip-cost");

        repairButton = new Button(Repair) { text = "REPAIR" };
        repairButton.AddToClassList("ship-button");

        tooltip.Add(tooltipName);
        tooltip.Add(tooltipDurability);
        tooltip.Add(tooltipCost);
        tooltip.Add(repairButton);

        tooltip.style.width = TooltipWidth;
        tooltip.style.display = DisplayStyle.None;
        overlay.Add(tooltip);
        FloatingTooltip.Attach(tooltip);
    }

    void DrawTooltip()
    {
        bool show = selected != null && selected.IsBuilt;
        if (!show)
        {
            FloatingTooltip.Hide(tooltip);
            return;
        }

        var layout = selected.Layout;
        var cell = new Rect(
            layout.position.x * cellSize,
            layout.position.y * cellSize,
            layout.size.x * cellSize - SlotGap,
            layout.size.y * cellSize - SlotGap);
        FloatingTooltip.ShowBeside(tooltip, map.LocalToWorld(cell));

        tooltipName.text = selected.DisplayName;
        tooltipDurability.text = $"{Percent(selected.Durability)}% durability";
        tooltipDurability.EnableInClassList(HeavyClass, selected.Damage >= HeavyThreshold);

        tooltipCost.Clear();
        if (selected.Damage <= 0f)
        {
            tooltipCost.Add(CreateLabel("No damage", "ship-muted"));
        }
        else
        {
            tooltipCost.Add(CreateLabel("Repair cost", "ship-cost-header"));
            foreach (var cost in ship.RepairCost(selected))
                tooltipCost.Add(CreateCostRow(cost));
        }

        repairButton.SetEnabled(ship.CanRepair(selected));
    }

    void DrawBuildMenu()
    {
        buildList.Clear();

        bool emptySelected = selected != null && !selected.IsBuilt;
        buildTitle.text = emptySelected ? selected.DisplayName : "Build";
        buildHint.style.display = emptySelected ? DisplayStyle.None : DisplayStyle.Flex;
        if (!emptySelected) return;

        var options = ship.OptionsFor(selected);
        if (options.Count == 0)
        {
            buildList.Add(CreateLabel("Nothing left to build here", "ship-muted"));
            return;
        }

        foreach (var room in options)
            buildList.Add(CreateBuildRow(room));
    }

    VisualElement CreateBuildRow(RoomDefinition room)
    {
        bool affordable = ship.CanBuild(selected, room);

        var row = new VisualElement();
        row.AddToClassList("ship-build-row");
        row.EnableInClassList(UnavailableClass, !affordable);

        var top = new VisualElement();
        top.AddToClassList("ship-build-top");
        top.Add(CreateLabel(room.DisplayName, "ship-build-name"));

        var slot = selected;
        var craft = new Button(() => Build(slot, room)) { text = "CRAFT" };
        craft.AddToClassList("ship-button");
        craft.SetEnabled(affordable);
        top.Add(craft);

        var costs = new VisualElement();
        costs.AddToClassList("ship-build-costs");
        foreach (var cost in room.BuildCost)
            costs.Add(CreateCostRow(cost));

        row.Add(top);
        row.Add(costs);

        return row;
    }

    VisualElement CreateCostRow(Ingredient cost)
    {
        int owned = inventory != null ? inventory.CountOf(cost.item) : 0;

        var row = new VisualElement();
        row.AddToClassList("requirement-row");
        row.AddToClassList(owned >= cost.amount ? MetClass : MissingClass);

        row.Add(CreateLabel(cost.item != null ? cost.item.DisplayName : "?", "requirement-name"));
        row.Add(CreateLabel($"{owned}/{cost.amount}", "requirement-value"));

        return row;
    }

    void DrawResources()
    {
        resourceBar.Clear();

        if (inventory == null || inventory.Items.Count == 0)
        {
            resourceBar.Add(CreateLabel("No resources", "ship-muted"));
            return;
        }

        foreach (var item in inventory.Items)
        {
            var entry = new VisualElement();
            entry.AddToClassList("ship-resource");

            if (item.Icon != null)
            {
                var icon = new VisualElement();
                icon.AddToClassList("ship-resource-icon");
                icon.style.backgroundImage = new StyleBackground(item.Icon);
                entry.Add(icon);
            }

            entry.Add(CreateLabel($"{item.DisplayName} {inventory.CountOf(item)}", "ship-resource-label"));
            resourceBar.Add(entry);
        }
    }

    void Build(ShipSlot slot, RoomDefinition room)
    {
        if (ship.TryBuild(slot, room))
        {
            AudioManager.Play(Sound.RoomBuilt);
            selected = null;
            Refresh();
        }
        else
        {
            AudioManager.Play(Sound.Error);
        }
    }

    void Repair()
    {
        if (selected != null && ship.TryRepair(selected)) AudioManager.Play(Sound.RoomRepaired);
        else AudioManager.Play(Sound.Error);
    }

    void DrawLaunchStatus()
    {
        float total = ship.TotalRepair;
        bool ready = ship.ReadyToLaunch;

        repairFill.style.width = Length.Percent(total * 100f);
        repairFill.EnableInClassList("complete", ready);
        repairValue.text = $"{(ready ? 100 : Mathf.Min(99, Mathf.FloorToInt(total * 100f)))}%";

        launchWarning.style.display = ready ? DisplayStyle.None : DisplayStyle.Flex;
        launchButton.style.display = ready ? DisplayStyle.Flex : DisplayStyle.None;
    }

    void Launch()
    {
        if (ship == null || !ship.ReadyToLaunch) return;

        Close();
        GameManager.Instance.SetState(GameState.Win);
    }

    void HandleStateChanged(GameState state)
    {
        if (state != GameState.Playing) Close();
        UpdateHint();
    }

    static Label CreateLabel(string text, string className)
    {
        var label = new Label(text) { pickingMode = PickingMode.Ignore };
        label.AddToClassList(className);
        return label;
    }

    static int Percent(float value) => Mathf.RoundToInt(value * 100f);

    static void DrawDashedBorder(MeshGenerationContext context)
    {
        var element = context.visualElement;
        float width = element.layout.width;
        float height = element.layout.height;
        if (width <= 0f || height <= 0f) return;

        float inset = DashLine * 0.5f;
        var topLeft = new Vector2(inset, inset);
        var topRight = new Vector2(width - inset, inset);
        var bottomRight = new Vector2(width - inset, height - inset);
        var bottomLeft = new Vector2(inset, height - inset);

        var painter = context.painter2D;
        painter.strokeColor = element.resolvedStyle.color;
        painter.lineWidth = DashLine;
        painter.lineCap = LineCap.Butt;

        painter.BeginPath();
        DashedLine(painter, topLeft, topRight);
        DashedLine(painter, topRight, bottomRight);
        DashedLine(painter, bottomRight, bottomLeft);
        DashedLine(painter, bottomLeft, topLeft);
        painter.Stroke();
    }

    static void DashedLine(Painter2D painter, Vector2 from, Vector2 to)
    {
        float length = Vector2.Distance(from, to);
        if (length <= 0f) return;

        var direction = (to - from) / length;
        for (float start = 0f; start < length; start += DashLength + DashGap)
        {
            painter.MoveTo(from + direction * start);
            painter.LineTo(from + direction * Mathf.Min(start + DashLength, length));
        }
    }
}
