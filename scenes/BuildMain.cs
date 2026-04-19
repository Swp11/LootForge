using Godot;

public partial class BuildMain : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: main");

        var temp = new Node();
        var root = new Node2D();
        root.Name = "Main";
        temp.AddChild(root);

        // Main menu UI
        var canvasLayer = new CanvasLayer();
        canvasLayer.Name = "MainMenuUI";
        canvasLayer.Layer = 5;
        var menuControl = new Control();
        menuControl.Name = "MenuControl";
        menuControl.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var menuVBox = new VBoxContainer();
        menuVBox.Name = "MenuVBox";
        menuVBox.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.Center);
        menuVBox.CustomMinimumSize = new Vector2(300, 200);
        menuVBox.OffsetLeft = -150;
        menuVBox.OffsetTop = -100;
        menuVBox.OffsetRight = 150;
        menuVBox.OffsetBottom = 100;
        var titleLabel = new Label();
        titleLabel.Name = "TitleLabel";
        titleLabel.Text = "LOOTFORGE";
        titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
        menuVBox.AddChild(titleLabel);
        var startBtn = new Button();
        startBtn.Name = "StartButton";
        startBtn.Text = "Start Farming";
        menuVBox.AddChild(startBtn);
        var forgeBtn = new Button();
        forgeBtn.Name = "ForgeButton";
        forgeBtn.Text = "Open Forge";
        menuVBox.AddChild(forgeBtn);
        menuControl.AddChild(menuVBox);
        canvasLayer.AddChild(menuControl);
        root.AddChild(canvasLayer);

        root.SetScript(GD.Load("res://scripts/MainScene.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/main.tscn");
    }
}
