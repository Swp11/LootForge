using Godot;

public partial class BuildDungeon : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: dungeon");

        var temp = new Node();
        var root = new Node2D();
        root.Name = "Dungeon";
        temp.AddChild(root);

        var roomContainer = new Node2D();
        roomContainer.Name = "RoomContainer";
        root.AddChild(roomContainer);

        var playerScene = GD.Load<PackedScene>("res://scenes/player.tscn");
        var player = playerScene.Instantiate<Node2D>();
        player.Name = "Player";
        player.Position = new Vector2(200, 400);
        root.AddChild(player);

        var hudScene = GD.Load<PackedScene>("res://scenes/hud.tscn");
        var hud = hudScene.Instantiate();
        hud.Name = "HUD";
        root.AddChild(hud);

        root.SetScript(GD.Load("res://scripts/DungeonScene.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/dungeon.tscn");
    }
}
