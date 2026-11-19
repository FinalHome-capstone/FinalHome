using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShipSlotLayout
{
    public string id;
    public string label;
    public RoomKind kind = RoomKind.Room;
    public Vector2Int position;
    public Vector2Int size = Vector2Int.one;
    public RoomDefinition startingRoom;
    [Range(0f, 1f)] public float startingDamage;
    [Tooltip("Ids of slots that must all be built before this slot appears. Leave empty to always show it.")]
    public string[] requires = Array.Empty<string>();
}

[CreateAssetMenu(menuName = "FinalHome/Ship Layout", fileName = "ShipLayout")]
public class ShipLayout : ScriptableObject
{
    [SerializeField] List<ShipSlotLayout> slots = new();
    [SerializeField] List<RoomDefinition> buildableRooms = new();

    public IReadOnlyList<ShipSlotLayout> Slots => slots;
    public IReadOnlyList<RoomDefinition> BuildableRooms => buildableRooms;
}
