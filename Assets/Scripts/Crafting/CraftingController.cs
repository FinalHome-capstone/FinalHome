using System;
using UnityEngine;

[RequireComponent(typeof(CraftingPanel))]
public class CraftingController : MonoBehaviour
{
    CraftingPanel panel;
    PlayerInventory inventory;

    public event Action<CraftingRecipe> Crafted;

    void Start()
    {
        panel = GetComponent<CraftingPanel>();
        inventory = PlayerInventory.Instance;

        if (inventory == null)
        {
            Debug.LogWarning("CraftingController could not find a PlayerInventory.");
            return;
        }

        panel.CountOf = inventory.CountOf;
        panel.CanCraft = recipe => recipe != null && recipe.Result != null && inventory.Has(recipe.Ingredients);
        panel.OnCraftRequested += Craft;
        inventory.Changed += RefreshPanel;
        panel.Refresh();
    }

    void OnDestroy()
    {
        if (panel != null) panel.OnCraftRequested -= Craft;
        if (inventory != null) inventory.Changed -= RefreshPanel;
    }

    void Craft(CraftingRecipe recipe)
    {
        if (recipe == null || recipe.Result == null) return;
        if (!inventory.TryRemove(recipe.Ingredients)) return;

        inventory.Add(recipe.Result, recipe.ResultAmount);
        Crafted?.Invoke(recipe);
    }

    void RefreshPanel()
    {
        if (panel.IsOpen) panel.Refresh();
    }
}
