using Godot;
using System.Collections.Generic;

public partial class ForgeScene : Control
{
    private ItemList _inventoryList = null!;
    private Label _anvilRecipeName = null!;
    private ItemList _recipeBook = null!;
    private Button _forgeButton = null!;
    private string _selectedRecipeId = "";

    public override void _Ready()
    {
        CraftingManager.Instance.ItemCrafted += OnItemCrafted;
        // nodes wired in scene builder
    }

    private void RefreshInventory()
    {
    }

    private void RefreshRecipeBook()
    {
    }

    private void OnRecipeSelected(int index)
    {
    }

    private void OnForgePressed()
    {
        if (!string.IsNullOrEmpty(_selectedRecipeId))
            CraftingManager.Instance.Craft(_selectedRecipeId);
    }

    private void OnItemCrafted(string itemId)
    {
        RefreshInventory();
    }
}
