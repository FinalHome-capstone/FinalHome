using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct Ingredient
{
    public ItemDefinition item;
    [Min(1)] public int amount;
}

[CreateAssetMenu(menuName = "FinalHome/Crafting Recipe", fileName = "NewRecipe")]
public class CraftingRecipe : ScriptableObject
{
    [SerializeField] ItemDefinition result;
    [SerializeField] ItemCategory category;
    [SerializeField] Ingredient[] ingredients = Array.Empty<Ingredient>();

    public ItemDefinition Result => result;
    public ItemCategory Category => category;
    public IReadOnlyList<Ingredient> Ingredients => ingredients;
    public string DisplayName => result != null ? result.DisplayName : name;
}
