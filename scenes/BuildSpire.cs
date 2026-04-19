using Godot;

public partial class BuildSpire : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: spire");

        var temp = new Node();
        var root = new Node2D();
        root.Name = "Spire";
        temp.AddChild(root);

        var floorContainer = new Node2D();
        floorContainer.Name = "FloorContainer";
        root.AddChild(floorContainer);

        var playerScene = GD.Load<PackedScene>("res://scenes/player.tscn");
        var player = playerScene.Instantiate<Node2D>();
        player.Name = "Player";
        player.Position = new Vector2(200, 400);
        root.AddChild(player);

        var hudScene = GD.Load<PackedScene>("res://scenes/hud.tscn");
        var hud = hudScene.Instantiate();
        hud.Name = "HUD";
        root.AddChild(hud);

        root.SetScript(GD.Load("res://scripts/SpireScene.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/spire.tscn");
    }
}
