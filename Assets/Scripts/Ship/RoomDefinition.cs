using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FinalHome/Ship Room", fileName = "NewRoom")]
public class RoomDefinition : ScriptableObject
{
    [SerializeField] string displayName;
    [SerializeField] RoomKind kind = RoomKind.Room;
    [SerializeField] bool onePerShip = true;
    [SerializeField] Ingredient[] buildCost = Array.Empty<Ingredient>();
    [Tooltip("Cost to repair the room from 0% back to 100%. Partial damage costs a share of this, rounded up.")]
    [SerializeField] Ingredient[] fullRepairCost = Array.Empty<Ingredient>();

    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
    public RoomKind Kind => kind;
    public bool OnePerShip => onePerShip;
    public IReadOnlyList<Ingredient> BuildCost => buildCost;
    public IReadOnlyList<Ingredient> FullRepairCost => fullRepairCost;
}
