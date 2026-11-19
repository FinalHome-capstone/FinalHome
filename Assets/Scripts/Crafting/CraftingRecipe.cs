using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct Ingredient
{
    public ItemDefinition item;
    [Min(1)] public int amount;

    public Ingredient(ItemDefinition item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }
}

[CreateAssetMenu(menuName = "FinalHome/Crafting Recipe", fileName = "NewRecipe")]
public class CraftingRecipe : ScriptableObject
{
    [SerializeField] ItemDefinition result;
    [SerializeField, Min(1)] int resultAmount = 1;
    [SerializeField] ItemCategory category;
    [SerializeField] Ingredient[] ingredients = Array.Empty<Ingredient>();

    public ItemDefinition Result => result;
    public int ResultAmount => Mathf.Max(1, resultAmount);
    public ItemCategory Category => category;
    public IReadOnlyList<Ingredient> Ingredients => ingredients;
    public string DisplayName => result != null ? result.DisplayName : name;
}
