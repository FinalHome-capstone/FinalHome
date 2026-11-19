using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipSlot
{
    public ShipSlotLayout Layout { get; }
    public RoomDefinition Room { get; internal set; }
    public float Damage { get; internal set; }

    public bool IsBuilt => Room != null;
    public float Durability => 1f - Damage;
    public string DisplayName => IsBuilt && Room != Layout.startingRoom ? Room.DisplayName : Layout.label;

    public ShipSlot(ShipSlotLayout layout)
    {
        Layout = layout;
        Room = layout.startingRoom;
        Damage = layout.startingRoom != null ? Mathf.Clamp01(layout.startingDamage) : 0f;
    }
}

public class ShipState : MonoBehaviour
{
    public static ShipState Instance { get; private set; }

    [SerializeField] ShipLayout layout;

    readonly List<ShipSlot> slots = new();
    readonly List<RoomDefinition> options = new();

    public event Action Changed;

    public IReadOnlyList<ShipSlot> Slots => slots;

    void Awake()
    {
        Instance = this;

        if (layout == null)
        {
            Debug.LogWarning("ShipState has no ShipLayout assigned.");
            return;
        }

        foreach (var slotLayout in layout.Slots)
            slots.Add(new ShipSlot(slotLayout));
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool IsUnlocked(ShipSlot slot)
    {
        if (slot == null) return false;

        var requires = slot.Layout.requires;
        if (requires == null) return true;

        foreach (var id in requires)
        {
            if (string.IsNullOrEmpty(id)) continue;

            var required = FindSlot(id);
            if (required == null || !required.IsBuilt) return false;
        }

        return true;
    }

    public ShipSlot FindSlot(string id)
    {
        foreach (var slot in slots)
            if (slot.Layout.id == id) return slot;

        return null;
    }

    public IReadOnlyList<RoomDefinition> OptionsFor(ShipSlot slot)
    {
        options.Clear();
        if (slot == null || slot.IsBuilt || layout == null || !IsUnlocked(slot)) return options;

        foreach (var room in layout.BuildableRooms)
        {
            if (room == null || room.Kind != slot.Layout.kind) continue;
            if (room.OnePerShip && IsBuilt(room)) continue;

            options.Add(room);
        }

        return options;
    }

    public bool IsBuilt(RoomDefinition room)
    {
        foreach (var slot in slots)
            if (slot.Room == room) return true;

        return false;
    }

    public bool CanBuild(ShipSlot slot, RoomDefinition room)
    {
        if (slot == null || room == null || slot.IsBuilt) return false;
        if (room.Kind != slot.Layout.kind || !IsUnlocked(slot)) return false;
        if (room.OnePerShip && IsBuilt(room)) return false;

        return Inventory != null && Inventory.Has(room.BuildCost);
    }

    public bool TryBuild(ShipSlot slot, RoomDefinition room)
    {
        if (!CanBuild(slot, room)) return false;
        if (!Inventory.TryRemove(room.BuildCost)) return false;

        slot.Room = room;
        slot.Damage = 0f;
        Changed?.Invoke();
        return true;
    }

    public List<Ingredient> RepairCost(ShipSlot slot)
    {
        var cost = new List<Ingredient>();
        if (slot == null || !slot.IsBuilt || slot.Damage <= 0f) return cost;

        foreach (var full in slot.Room.FullRepairCost)
        {
            if (full.item == null || full.amount <= 0) continue;

            int amount = Mathf.Max(1, Mathf.CeilToInt(full.amount * slot.Damage));
            cost.Add(new Ingredient(full.item, amount));
        }

        return cost;
    }

    public bool CanRepair(ShipSlot slot)
    {
        if (slot == null || !slot.IsBuilt || slot.Damage <= 0f) return false;

        return Inventory != null && Inventory.Has(RepairCost(slot));
    }

    public bool TryRepair(ShipSlot slot)
    {
        if (!CanRepair(slot)) return false;
        if (!Inventory.TryRemove(RepairCost(slot))) return false;

        slot.Damage = 0f;
        Changed?.Invoke();
        return true;
    }

    // logic - storms should call this or DamageRandom when they hit the ship
    public void Damage(ShipSlot slot, float amount)
    {
        if (slot == null || !slot.IsBuilt || amount <= 0f) return;

        slot.Damage = Mathf.Clamp01(slot.Damage + amount);
        Changed?.Invoke();
    }

    public float TotalRepair
    {
        get
        {
            if (slots.Count == 0) return 0f;

            float total = 0f;
            foreach (var slot in slots)
                if (slot.IsBuilt) total += slot.Durability;

            return total / slots.Count;
        }
    }

    public bool ReadyToLaunch
    {
        get
        {
            if (slots.Count == 0) return false;

            foreach (var slot in slots)
                if (!slot.IsBuilt || slot.Damage > 0f) return false;

            return true;
        }
    }

    public bool ForceBuild(ShipSlot slot, RoomDefinition room)
    {
        if (slot == null || room == null || slot.IsBuilt) return false;

        slot.Room = room;
        slot.Damage = 0f;
        Changed?.Invoke();
        return true;
    }

    public void SetDamage(ShipSlot slot, float damage)
    {
        if (slot == null || !slot.IsBuilt) return;

        slot.Damage = Mathf.Clamp01(damage);
        Changed?.Invoke();
    }

    public void DamageRandom(float minAmount, float maxAmount)
    {
        bool any = false;

        foreach (var slot in slots)
        {
            if (!slot.IsBuilt) continue;

            slot.Damage = Mathf.Clamp01(slot.Damage + UnityEngine.Random.Range(minAmount, maxAmount));
            any = true;
        }

        if (any) Changed?.Invoke();
    }

    static PlayerInventory Inventory => PlayerInventory.Instance;
}
