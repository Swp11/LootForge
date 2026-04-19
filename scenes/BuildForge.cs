using Godot;

public partial class BuildForge : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: forge");

        var temp = new Node();
        var root = new Control();
        root.Name = "Forge";
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        temp.AddChild(root);

        // Three-panel layout
        var panels = new HBoxContainer();
        panels.Name = "PanelsContainer";
        panels.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        panels.AddThemeConstantOverride("separation", 4);
        root.AddChild(panels);

        // Left: inventory
        var inventoryPanel = new PanelContainer();
        inventoryPanel.Name = "InventoryPanel";
        inventoryPanel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        var inventoryList = new ItemList();
        inventoryList.Name = "InventoryList";
        inventoryPanel.AddChild(inventoryList);
        panels.AddChild(inventoryPanel);

        // Center: anvil
        var anvilPanel = new PanelContainer();
        anvilPanel.Name = "AnvilPanel";
        anvilPanel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        var anvilVBox = new VBoxContainer();
        anvilVBox.Name = "AnvilVBox";
        var recipeName = new Label();
        recipeName.Name = "AnvilRecipeName";
        recipeName.Text = "Select a recipe";
        recipeName.HorizontalAlignment = HorizontalAlignment.Center;
        anvilVBox.AddChild(recipeName);
        var forgeBtn = new Button();
        forgeBtn.Name = "ForgeButton";
        forgeBtn.Text = "FORGE";
        forgeBtn.CustomMinimumSize = new Vector2(0, 60);
        anvilVBox.AddChild(forgeBtn);
        var dismantleBtn = new Button();
        dismantleBtn.Name = "DismantleButton";
        dismantleBtn.Text = "Dismantle";
        anvilVBox.AddChild(dismantleBtn);
        anvilPanel.AddChild(anvilVBox);
        panels.AddChild(anvilPanel);

        // Right: recipe book
        var recipePanel = new PanelContainer();
        recipePanel.Name = "RecipeBookPanel";
        recipePanel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        var recipeList = new ItemList();
        recipeList.Name = "RecipeBook";
        recipePanel.AddChild(recipeList);
        panels.AddChild(recipePanel);

        root.SetScript(GD.Load("res://scripts/ForgeScene.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/forge.tscn");
    }
}
