using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class CraftingPanel : MonoBehaviour
{
    [Serializable]
    public class CategoryTab
    {
        public ItemCategory category;
        // art - tab icons for weapons tools and consumables - shows the name as text without them
        public Sprite icon;
    }

    const string SelectedClass = "selected";
    const string UnavailableClass = "unavailable";
    const string MissingClass = "missing";

    [SerializeField]
    List<CategoryTab> categories = new()
    {
        new CategoryTab { category = ItemCategory.Weapons },
        new CategoryTab { category = ItemCategory.Tools },
        new CategoryTab { category = ItemCategory.Consumables }
    };

    // logic - recipes list is empty so the screen says no recipes - make recipe and item assets and drag them in here
    [SerializeField] List<CraftingRecipe> recipes = new();

    // logic - set CanCraft and CountOf from the inventory so the craft button and the have over need numbers work
    public Func<CraftingRecipe, bool> CanCraft { get; set; }
    public Func<ItemDefinition, int> CountOf { get; set; }
    public bool IsOpen { get; private set; }

    // logic - nothing listens to this yet - take the ingredients and give the item here
    public event Action<CraftingRecipe> OnCraftRequested;

    readonly List<Button> tabButtons = new();

    VisualElement overlay;
    VisualElement tabBar;
    ScrollView recipeList;
    Label recipeName;
    VisualElement recipeIcon;
    VisualElement ingredientList;
    Button craftButton;
    Label interactHint;
    InventoryOverlay inventory;
    GameManager gameManager;

    ItemCategory currentCategory;
    CraftingRecipe selectedRecipe;
    bool stationInRange;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        overlay = root.Q("crafting-overlay");
        tabBar = root.Q("craft-tabs");
        recipeList = root.Q<ScrollView>("recipe-list");
        recipeName = root.Q<Label>("recipe-name");
        recipeIcon = root.Q("recipe-icon");
        ingredientList = root.Q("ingredient-list");
        craftButton = root.Q<Button>("craft-button");
        interactHint = root.Q<Label>("interact-hint");
        inventory = GetComponent<InventoryOverlay>();

        craftButton.clicked += RequestCraft;

        BuildTabs();
        if (categories.Count > 0)
            ShowCategory(categories[0].category);

        gameManager = GameManager.Instance;
        gameManager.OnStateChanged += HandleStateChanged;
    }

    void OnDisable()
    {
        if (craftButton != null) craftButton.clicked -= RequestCraft;
        if (gameManager != null) gameManager.OnStateChanged -= HandleStateChanged;
    }

    // testing - C opens this for now - remove once benches are placed in the world
    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.cKey.wasPressedThisFrame) return;

        Toggle();
    }

    public void Open()
    {
        if (IsOpen) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        IsOpen = true;
        if (inventory != null) inventory.Close();

        AudioManager.Instance.PlaySfx("ToolsOpen");

        PanelTransition.Show(overlay);
        UpdateHint();
        Refresh();
    }

    public void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        AudioManager.Instance.PlaySfx("ToolsClose");
        PanelTransition.Hide(overlay);
        UpdateHint();
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void SetStationInRange(bool inRange)
    {
        stationInRange = inRange;
        UpdateHint();
    }

    public void Refresh() => ShowCategory(currentCategory);

    void UpdateHint()
    {
        if (interactHint != null)
            interactHint.style.display = stationInRange && !IsOpen ? DisplayStyle.Flex : DisplayStyle.None;
    }

    void BuildTabs()
    {
        tabBar.Clear();
        tabButtons.Clear();

        foreach (var tab in categories)
        {
            var button = new Button();
            button.AddToClassList("craft-tab");

            if (tab.icon != null)
            {
                var icon = new VisualElement();
                icon.AddToClassList("craft-tab-icon");
                icon.style.backgroundImage = new StyleBackground(tab.icon);
                button.Add(icon);
            }
            else
            {
                button.text = tab.category.ToString();
            }

            var category = tab.category;
            button.clicked += () => ShowCategory(category);

            tabBar.Add(button);
            tabButtons.Add(button);
        }
    }

    void ShowCategory(ItemCategory category)
    {
        currentCategory = category;

        for (int i = 0; i < tabButtons.Count; i++)
            tabButtons[i].EnableInClassList(SelectedClass, categories[i].category == category);

        recipeList.Clear();

        CraftingRecipe first = null;
        bool selectionStillShown = false;

        foreach (var recipe in recipes)
        {
            if (recipe == null || recipe.Category != category) continue;

            recipeList.Add(CreateRecipeRow(recipe));
            first ??= recipe;
            if (recipe == selectedRecipe) selectionStillShown = true;
        }

        Select(selectionStillShown ? selectedRecipe : first);
    }

    VisualElement CreateRecipeRow(CraftingRecipe recipe)
    {
        var row = new VisualElement { focusable = true, userData = recipe };
        row.AddToClassList("recipe-row");
        row.EnableInClassList(UnavailableClass, !IsCraftable(recipe));

        var icon = new VisualElement();
        icon.AddToClassList("recipe-row-icon");
        SetIcon(icon, recipe.Result);

        var label = new Label(recipe.DisplayName);
        label.AddToClassList("recipe-row-name");

        row.Add(icon);
        row.Add(label);
        row.RegisterCallback<ClickEvent>(_ => Select(recipe));

        return row;
    }

    void Select(CraftingRecipe recipe)
    {
        selectedRecipe = recipe;

        foreach (var row in recipeList.contentContainer.Children())
            row.EnableInClassList(SelectedClass, row.userData == (object)recipe);

        bool hasRecipe = recipe != null;

        recipeName.text = hasRecipe ? recipe.DisplayName : "No recipes";
        SetIcon(recipeIcon, hasRecipe ? recipe.Result : null);

        ingredientList.Clear();
        if (hasRecipe)
        {
            foreach (var ingredient in recipe.Ingredients)
                ingredientList.Add(CreateIngredient(ingredient));
        }

        craftButton.SetEnabled(hasRecipe && IsCraftable(recipe));
    }

    VisualElement CreateIngredient(Ingredient ingredient)
    {
        int owned = CountOf?.Invoke(ingredient.item) ?? 0;

        var entry = new VisualElement();
        entry.AddToClassList("ingredient");
        entry.EnableInClassList(MissingClass, owned < ingredient.amount);

        var icon = new VisualElement();
        icon.AddToClassList("ingredient-icon");
        SetIcon(icon, ingredient.item);

        var amount = new Label($"{owned}/{ingredient.amount}");
        amount.AddToClassList("ingredient-amount");

        entry.Add(icon);
        entry.Add(amount);

        return entry;
    }

    bool IsCraftable(CraftingRecipe recipe) => CanCraft != null && CanCraft(recipe);

    void RequestCraft()
    {
        if (selectedRecipe == null || !IsCraftable(selectedRecipe)) return;

        AudioManager.Instance.PlaySfx("Building");
        OnCraftRequested?.Invoke(selectedRecipe);
        Refresh();
    }

    void HandleStateChanged(GameState state)
    {
        if (state != GameState.Playing) Close();
    }

    static void SetIcon(VisualElement element, ItemDefinition item)
    {
        element.style.backgroundImage = item != null && item.Icon != null
            ? new StyleBackground(item.Icon)
            : new StyleBackground(StyleKeyword.None);
    }
}
