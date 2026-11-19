using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Serializable]
    public class TileDrop
    {
        [Tooltip("Tile asset names that give this item when mined, e.g. Rock and StoneTile.")]
        public string[] tileNames = Array.Empty<string>();
        public ItemDefinition item;
        [Min(1)] public int amount = 1;
    }

    public static PlayerInventory Instance { get; private set; }

    // testing - starting resources so crafting and building can be tried right away
    [SerializeField] List<Ingredient> startingItems = new();
    [SerializeField] List<TileDrop> tileDrops = new();

    readonly Dictionary<ItemDefinition, int> counts = new();
    readonly List<ItemDefinition> order = new();

    public event Action Changed;
    public event Action<ItemDefinition, int> Collected;

    public IReadOnlyList<ItemDefinition> Items => order;

    void Awake()
    {
        Instance = this;

        foreach (var entry in startingItems)
            AddSilently(entry.item, entry.amount);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public int CountOf(ItemDefinition item)
    {
        return item != null && counts.TryGetValue(item, out int count) ? count : 0;
    }

    public void Add(ItemDefinition item, int amount)
    {
        if (!AddSilently(item, amount)) return;

        Changed?.Invoke();
    }

    public bool CollectTile(string tileName)
    {
        if (string.IsNullOrEmpty(tileName)) return false;

        foreach (var drop in tileDrops)
        {
            if (drop.item == null || Array.IndexOf(drop.tileNames, tileName) < 0) continue;

            Add(drop.item, drop.amount);
            Collected?.Invoke(drop.item, drop.amount);
            return true;
        }

        return false;
    }

    public bool Has(IReadOnlyList<Ingredient> ingredients)
    {
        if (ingredients == null) return true;

        foreach (var ingredient in ingredients)
        {
            if (ingredient.item == null) continue;
            if (CountOf(ingredient.item) < ingredient.amount) return false;
        }

        return true;
    }

    public bool TryRemove(IReadOnlyList<Ingredient> ingredients)
    {
        if (!Has(ingredients)) return false;

        if (ingredients != null)
        {
            foreach (var ingredient in ingredients)
            {
                if (ingredient.item == null || ingredient.amount <= 0) continue;

                int left = counts[ingredient.item] - ingredient.amount;
                if (left > 0)
                {
                    counts[ingredient.item] = left;
                }
                else
                {
                    counts.Remove(ingredient.item);
                    order.Remove(ingredient.item);
                }
            }
        }

        Changed?.Invoke();
        return true;
    }

    bool AddSilently(ItemDefinition item, int amount)
    {
        if (item == null || amount <= 0) return false;

        if (counts.TryGetValue(item, out int count))
        {
            counts[item] = count + amount;
        }
        else
        {
            counts[item] = amount;
            order.Add(item);
        }

        return true;
    }
}
