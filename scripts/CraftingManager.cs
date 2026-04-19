using Godot;
using System.Collections.Generic;

public partial class CraftingManager : Node
{
    [Signal] public delegate void ItemCraftedEventHandler(string itemId);
    [Signal] public delegate void RecipeUnlockedEventHandler(string recipeId);

    public static CraftingManager Instance { get; private set; } = null!;

    private List<RecipeData> _recipes = new();

    public override void _Ready()
    {
        Instance = this;
        InitializeRecipes();
    }

    private void InitializeRecipes()
    {
    }

    public bool CanCraft(string recipeId)
    {
        return false;
    }

    public void Craft(string recipeId)
    {
    }

    public void Dismantle(string itemId)
    {
    }

    public List<RecipeData> GetRecipesForType(string type)
    {
        return new();
    }
}
