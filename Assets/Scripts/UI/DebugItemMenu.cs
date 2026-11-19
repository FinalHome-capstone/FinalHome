using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class DebugItemMenu : MonoBehaviour, IGameMenu
{
    static readonly int[] Amounts = { 1, 5, 10, 100 };
    static readonly int[] DamagePercents = { 10, 25, 50 };

    [Serializable]
    public class TeleportPoint
    {
        public string name;
        public Vector2 position;
    }

    [SerializeField] bool allowInReleaseBuilds;
    [SerializeField] List<ItemDefinition> items = new();
    [SerializeField] List<TeleportPoint> teleports = new();

    public bool IsOpen { get; private set; }

    readonly Dictionary<ItemDefinition, Label> countLabels = new();

    VisualElement panel;
    ScrollView list;
    VisualElement shipSection;
    PlayerInventory inventory;
    ShipState ship;
    Transform player;
    Rigidbody2D playerBody;
    Vector3? spawnPosition;

    bool Allowed => allowInReleaseBuilds || Application.isEditor || Debug.isDebugBuild;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        panel = root.Q("debug-panel");
        list = root.Q<ScrollView>("debug-item-list");

        GameMenus.Register(this);
    }

    void OnDisable()
    {
        GameMenus.Unregister(this);
    }

    void Start()
    {
        inventory = PlayerInventory.Instance;
        if (inventory != null) inventory.Changed += RefreshCounts;

        ship = ShipState.Instance;
        if (ship != null) ship.Changed += BuildShipSection;

        BuildList();
        StartCoroutine(RecordSpawn());
    }

    IEnumerator RecordSpawn()
    {
        yield return null;

        if (FindPlayer()) spawnPosition = player.position;
    }

    void OnDestroy()
    {
        if (inventory != null) inventory.Changed -= RefreshCounts;
        if (ship != null) ship.Changed -= BuildShipSection;
    }

    void Update()
    {
        if (!Allowed || Keyboard.current == null || !Keyboard.current.f1Key.wasPressedThisFrame) return;

        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        if (IsOpen || panel == null) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        IsOpen = true;
        GameMenus.CloseOthers(this);
        RefreshCounts();
        panel.style.display = DisplayStyle.Flex;
    }

    public void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        panel.style.display = DisplayStyle.None;
    }

    void BuildList()
    {
        if (list == null) return;

        list.Clear();
        countLabels.Clear();

        list.Add(SectionHeader("Teleport"));
        var teleportRow = new VisualElement();
        teleportRow.AddToClassList("debug-wrap-row");
        teleportRow.Add(DebugButton("Spawn", () =>
        {
            if (spawnPosition.HasValue) Teleport(spawnPosition.Value);
        }, "wide"));
        teleportRow.Add(DebugButton("Ship", TeleportToShip, "wide"));
        foreach (var point in teleports)
        {
            if (point == null || string.IsNullOrEmpty(point.name)) continue;

            var target = point.position;
            teleportRow.Add(DebugButton(point.name, () => Teleport(target), "wide"));
        }
        list.Add(teleportRow);

        list.Add(SectionHeader("Items"));

        foreach (var item in items)
        {
            if (item == null || countLabels.ContainsKey(item)) continue;

            var row = new VisualElement();
            row.AddToClassList("debug-row");

            var icon = new VisualElement();
            icon.AddToClassList("debug-icon");
            if (item.Icon != null) icon.style.backgroundImage = new StyleBackground(item.Icon);
            row.Add(icon);

            var name = new Label(item.DisplayName);
            name.AddToClassList("debug-name");
            row.Add(name);

            var count = new Label();
            count.AddToClassList("debug-count");
            row.Add(count);
            countLabels[item] = count;

            foreach (int amount in Amounts)
            {
                int add = amount;
                var button = new Button(() => Give(item, add)) { text = $"+{add}" };
                button.AddToClassList("debug-button");
                row.Add(button);
            }

            list.Add(row);
        }

        list.Add(SectionHeader("Ship damage"));

        shipSection = new VisualElement();
        list.Add(shipSection);

        RefreshCounts();
        BuildShipSection();
    }

    void BuildShipSection()
    {
        if (shipSection == null) return;

        shipSection.Clear();

        if (ship == null)
        {
            shipSection.Add(new Label("No ship found"));
            return;
        }

        var allRow = new VisualElement();
        allRow.AddToClassList("debug-row");
        var allName = new Label("All rooms");
        allName.AddToClassList("debug-name");
        allRow.Add(allName);
        allRow.Add(DebugButton("-20%", () => ship.DamageRandom(0.2f, 0.2f)));
        allRow.Add(DebugButton("Rnd", () => ship.DamageRandom(0.05f, 0.4f)));
        allRow.Add(DebugButton("Fix", () =>
        {
            foreach (var slot in ship.Slots) ship.SetDamage(slot, 0f);
        }));
        shipSection.Add(allRow);

        var buildRow = new VisualElement();
        buildRow.AddToClassList("debug-wrap-row");
        buildRow.Add(DebugButton("Build all (free)", BuildAllRooms, "wide"));
        shipSection.Add(buildRow);

        foreach (var slot in ship.Slots)
        {
            if (!slot.IsBuilt) continue;

            var row = new VisualElement();
            row.AddToClassList("debug-row");

            var name = new Label(slot.DisplayName);
            name.AddToClassList("debug-name");
            row.Add(name);

            var durability = new Label($"{Mathf.RoundToInt(slot.Durability * 100f)}%");
            durability.AddToClassList("debug-count");
            row.Add(durability);

            var target = slot;
            foreach (int percent in DamagePercents)
            {
                float amount = percent / 100f;
                row.Add(DebugButton($"-{percent}%", () => ship.Damage(target, amount)));
            }

            shipSection.Add(row);
        }
    }

    static Button DebugButton(string text, Action onClick, string extraClass = null)
    {
        var button = new Button(onClick) { text = text };
        button.AddToClassList("debug-button");
        if (extraClass != null) button.AddToClassList(extraClass);
        return button;
    }

    void BuildAllRooms()
    {
        foreach (var slot in ship.Slots)
        {
            if (slot.IsBuilt) continue;

            var options = ship.OptionsFor(slot);
            if (options.Count > 0) ship.ForceBuild(slot, options[0]);
        }
    }

    static Label SectionHeader(string text)
    {
        var header = new Label(text);
        header.AddToClassList("debug-section");
        return header;
    }

    void TeleportToShip()
    {
        var console = FindAnyObjectByType<ShipConsole>();
        if (console != null) Teleport(console.transform.position);
    }

    void Teleport(Vector3 target)
    {
        if (!FindPlayer()) return;

        target.z = player.position.z;
        player.position = target;

        if (playerBody != null)
        {
            playerBody.position = target;
            playerBody.linearVelocity = Vector2.zero;
        }

        Physics2D.SyncTransforms();
    }

    bool FindPlayer()
    {
        if (player != null) return true;

        var movement = FindAnyObjectByType<PlayerMovement>();
        if (movement == null) return false;

        player = movement.transform;
        playerBody = movement.GetComponent<Rigidbody2D>();
        return true;
    }

    void Give(ItemDefinition item, int amount)
    {
        if (inventory == null) inventory = PlayerInventory.Instance;
        if (inventory == null) return;

        inventory.Add(item, amount);
    }

    void RefreshCounts()
    {
        foreach (var pair in countLabels)
            pair.Value.text = inventory != null ? inventory.CountOf(pair.Key).ToString() : "-";
    }
}
