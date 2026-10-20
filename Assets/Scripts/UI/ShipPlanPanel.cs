using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[Serializable]
public class PlanRequirement
{
    public string label;
    [Min(0)] public int amount = 1;
}

[Serializable]
public class ShipPlan
{
    public string displayName;
    // art - plan icons - shows the name only without them
    public Sprite icon;
    [Min(1)] public int width = 1;
    [Min(1)] public int height = 1;
    public List<PlanRequirement> requirements = new();

    public ShipPlan() { }

    public ShipPlan(string displayName, int width, int height, params (string label, int amount)[] needs)
    {
        this.displayName = displayName;
        this.width = width;
        this.height = height;

        foreach (var need in needs)
            requirements.Add(new PlanRequirement { label = need.label, amount = need.amount });
    }
}

[RequireComponent(typeof(UIDocument))]
public class ShipPlanPanel : MonoBehaviour
{
    const string SelectedClass = "selected";
    const string UnavailableClass = "unavailable";
    const string MetClass = "met";
    const string MissingClass = "missing";

    // logic - placeholder plans and numbers - replace with the real ship parts and costs
    [SerializeField]
    List<ShipPlan> plans = new()
    {
        new ShipPlan("Bathroom", 4, 3, ("Floor tile", 12), ("Side wall tile", 6), ("Back wall tile", 4), ("Roof", 1)),
        new ShipPlan("Living Room", 6, 4, ("Floor tile", 24), ("Side wall tile", 8), ("Back wall tile", 6), ("Roof", 1), ("Sofa", 2), ("TV", 1)),
        new ShipPlan("Ops Room", 4, 3, ("Floor tile", 12), ("Side wall tile", 6), ("Back wall tile", 4), ("Roof", 1), ("Console", 1)),
        new ShipPlan("Battery", 2, 2, ("Floor tile", 4), ("Roof", 1), ("Battery cell", 2)),
        new ShipPlan("Bedroom", 5, 3, ("Floor tile", 15), ("Side wall tile", 6), ("Back wall tile", 5), ("Roof", 1), ("Bed", 1)),
        new ShipPlan("Storage Room", 5, 4, ("Floor tile", 20), ("Side wall tile", 8), ("Back wall tile", 5), ("Roof", 1), ("Crate", 4)),
        new ShipPlan("Turret", 3, 2, ("Turret kit", 1)),
        new ShipPlan("Antenna", 1, 2, ("Antenna kit", 1)),
        new ShipPlan("Ground Propeller", 1, 1, ("Propeller kit", 1))
    };

    // logic - set this so the requirements show owned over needed and place greys out when short
    public Func<string, int> CountOf { get; set; }
    public bool IsOpen { get; private set; }
    public ShipPlan SelectedPlan { get; private set; }

    // logic - start showing the plan on the grid when this fires
    public event Action<ShipPlan> OnPlanSelected;
    // logic - place the plan and take the materials when this fires
    public event Action<ShipPlan> OnPlaceRequested;

    VisualElement panel;
    ScrollView planList;
    VisualElement detail;
    Label planName;
    VisualElement requirementList;
    Button toggleButton;
    Button placeButton;
    GameManager gameManager;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        panel = root.Q("plan-panel");
        planList = root.Q<ScrollView>("plan-list");
        detail = root.Q("plan-detail");
        planName = root.Q<Label>("plan-name");
        requirementList = root.Q("plan-requirements");
        toggleButton = root.Q<Button>("build-toggle");
        placeButton = root.Q<Button>("place-button");

        toggleButton.clicked += Toggle;
        placeButton.clicked += RequestPlace;

        BuildList();
        Select(null);

        gameManager = GameManager.Instance;
        gameManager.OnStateChanged += HandleStateChanged;
    }

    void OnDisable()
    {
        if (toggleButton != null) toggleButton.clicked -= Toggle;
        if (placeButton != null) placeButton.clicked -= RequestPlace;
        if (gameManager != null) gameManager.OnStateChanged -= HandleStateChanged;
    }

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.bKey.wasPressedThisFrame) return;

        Toggle();
    }

    public void Open()
    {
        if (IsOpen) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        IsOpen = true;
        Refresh();
        PanelTransition.Show(panel);
    }

    public void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        PanelTransition.Hide(panel);
        Select(null);
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Refresh()
    {
        foreach (var row in planList.contentContainer.Children())
            row.EnableInClassList(UnavailableClass, !CanPlace((ShipPlan)row.userData));

        if (SelectedPlan != null) ShowDetail(SelectedPlan);
    }

    bool CanPlace(ShipPlan plan)
    {
        if (CountOf == null) return true;

        foreach (var need in plan.requirements)
            if (CountOf(need.label) < need.amount) return false;

        return true;
    }

    void BuildList()
    {
        planList.Clear();

        foreach (var plan in plans)
            planList.Add(CreateRow(plan));
    }

    VisualElement CreateRow(ShipPlan plan)
    {
        var row = new VisualElement { focusable = true, userData = plan };
        row.AddToClassList("plan-row");

        if (plan.icon != null)
        {
            var icon = new VisualElement();
            icon.AddToClassList("plan-row-icon");
            icon.style.backgroundImage = new StyleBackground(plan.icon);
            row.Add(icon);
        }

        var label = new Label(plan.displayName);
        label.AddToClassList("plan-row-name");
        row.Add(label);

        row.RegisterCallback<ClickEvent>(_ => Select(plan));

        return row;
    }

    void Select(ShipPlan plan)
    {
        SelectedPlan = plan;

        foreach (var row in planList.contentContainer.Children())
            row.EnableInClassList(SelectedClass, row.userData == plan);

        detail.style.display = plan != null ? DisplayStyle.Flex : DisplayStyle.None;
        if (plan == null) return;

        ShowDetail(plan);
        OnPlanSelected?.Invoke(plan);
    }

    void ShowDetail(ShipPlan plan)
    {
        planName.text = plan.displayName;

        requirementList.Clear();
        requirementList.Add(CreateRequirement("Height", plan.height.ToString(), null));
        requirementList.Add(CreateRequirement("Width", plan.width.ToString(), null));

        foreach (var need in plan.requirements)
        {
            if (CountOf == null)
            {
                requirementList.Add(CreateRequirement(need.label, $"x{need.amount}", null));
                continue;
            }

            int owned = CountOf(need.label);
            requirementList.Add(CreateRequirement(need.label, $"{owned}/{need.amount}", owned >= need.amount));
        }

        placeButton.SetEnabled(CanPlace(plan));
    }

    static VisualElement CreateRequirement(string label, string value, bool? met)
    {
        var row = new VisualElement();
        row.AddToClassList("requirement-row");

        if (met.HasValue) row.AddToClassList(met.Value ? MetClass : MissingClass);

        var name = new Label(label);
        name.AddToClassList("requirement-name");

        var amount = new Label(value);
        amount.AddToClassList("requirement-value");

        row.Add(name);
        row.Add(amount);

        return row;
    }

    void RequestPlace()
    {
        if (SelectedPlan == null || !CanPlace(SelectedPlan)) return;

        OnPlaceRequested?.Invoke(SelectedPlan);
        Refresh();
    }

    void HandleStateChanged(GameState state)
    {
        if (state != GameState.Playing) Close();
    }
}
