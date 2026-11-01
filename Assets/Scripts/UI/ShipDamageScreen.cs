using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[Serializable]
public class RoomStatus
{
    public string name;
    public bool built = true;
    [Range(0f, 1f)] public float damage;
}

[RequireComponent(typeof(UIDocument))]
public class ShipDamageScreen : MonoBehaviour
{
    const string NotBuiltClass = "not-built";
    const string HeavyClass = "heavy";
    const float HeavyThreshold = 0.6f;
    const int CellSize = 60;
    const int Columns = 7;

    // logic - room positions are hardcoded here - move them to the ship data when it exists
    static readonly Dictionary<string, RectInt> Layout = new()
    {
        ["Antenna"] = new RectInt(2, 0, 2, 1),
        ["Turret"] = new RectInt(4, 0, 2, 1),
        ["Bathroom"] = new RectInt(0, 1, 3, 2),
        ["Living Room"] = new RectInt(3, 1, 3, 2),
        ["Ops Room"] = new RectInt(6, 1, 1, 2),
        ["Storage Room"] = new RectInt(0, 3, 3, 2),
        ["Bedroom"] = new RectInt(3, 3, 3, 2),
        ["Battery"] = new RectInt(6, 3, 1, 2),
        ["Propeller L"] = new RectInt(1, 5, 1, 1),
        ["Propeller R"] = new RectInt(4, 5, 1, 1)
    };

    readonly List<RoomStatus> previewRooms = new()
    {
        new RoomStatus { name = "Antenna", damage = 0.55f },
        new RoomStatus { name = "Turret", damage = 0.1f },
        new RoomStatus { name = "Bathroom", damage = 0.15f },
        new RoomStatus { name = "Living Room", damage = 0.4f },
        new RoomStatus { name = "Ops Room", damage = 0.75f },
        new RoomStatus { name = "Storage Room", damage = 0.2f },
        new RoomStatus { name = "Bedroom", built = false },
        new RoomStatus { name = "Battery" },
        new RoomStatus { name = "Propeller L" },
        new RoomStatus { name = "Propeller R", damage = 0.3f }
    };

    public bool IsOpen { get; private set; }

    VisualElement overlay;
    VisualElement map;
    Button closeButton;
    GameManager gameManager;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        overlay = root.Q("damage-overlay");
        map = root.Q("damage-map");
        closeButton = root.Q<Button>("damage-close-button");

        closeButton.clicked += Hide;

        gameManager = GameManager.Instance;
        gameManager.OnStateChanged += HandleStateChanged;
    }

    void OnDisable()
    {
        if (closeButton != null) closeButton.clicked -= Hide;
        if (gameManager != null) gameManager.OnStateChanged -= HandleStateChanged;
    }

    // testing - G opens this with fake rooms - remove once a storm triggers it
    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.gKey.wasPressedThisFrame) return;

        if (IsOpen) Hide();
        else Show();
    }

    public void Show() => Show(previewRooms);

    // logic - call Show with the real rooms after a storm - room names must match the layout table or they go in an extra row
    public void Show(IReadOnlyList<RoomStatus> status)
    {
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        map.Clear();

        int extra = 0;
        int rows = 0;
        int columns = 0;

        foreach (var room in status)
        {
            if (!Layout.TryGetValue(room.name, out var cell))
            {
                cell = new RectInt(extra % Columns, 6 + extra / Columns, 1, 1);
                extra++;
            }

            map.Add(CreateRoom(room, cell));
            rows = Mathf.Max(rows, cell.yMax);
            columns = Mathf.Max(columns, cell.xMax);
        }

        map.style.width = columns * CellSize;
        map.style.height = rows * CellSize;

        IsOpen = true;
        AudioManager.Instance.PlaySfx("ShipImpact");
        PanelTransition.Show(overlay);
    }

    public void Hide()
    {
        if (!IsOpen) return;

        IsOpen = false;
        PanelTransition.Hide(overlay);
    }

    static VisualElement CreateRoom(RoomStatus room, RectInt cell)
    {
        var element = new VisualElement();
        element.AddToClassList("room");
        element.EnableInClassList(NotBuiltClass, !room.built);
        element.style.left = cell.x * CellSize;
        element.style.top = cell.y * CellSize;
        element.style.width = cell.width * CellSize - 4;
        element.style.height = cell.height * CellSize - 4;

        if (room.built)
        {
            var damage = new VisualElement { pickingMode = PickingMode.Ignore };
            damage.AddToClassList("room-damage");
            damage.EnableInClassList(HeavyClass, room.damage >= HeavyThreshold);
            damage.style.height = Length.Percent(room.damage * 100f);
            element.Add(damage);
        }

        var name = new Label(room.name) { pickingMode = PickingMode.Ignore };
        name.AddToClassList("room-name");
        element.Add(name);

        var percent = new Label(room.built ? $"{Mathf.RoundToInt(room.damage * 100f)}%" : "Not built")
        {
            pickingMode = PickingMode.Ignore
        };
        percent.AddToClassList("room-percent");
        element.Add(percent);

        return element;
    }

    void HandleStateChanged(GameState state)
    {
        if (state != GameState.Playing) Hide();
    }
}
