using Godot;

public partial class BuildBossArena : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: boss_arena");

        var temp = new Node();
        var root = new Node2D();
        root.Name = "BossArena";
        temp.AddChild(root);

        var bg = new Sprite2D();
        bg.Name = "Background";
        bg.ZIndex = -1;
        root.AddChild(bg);

        var playerScene = GD.Load<PackedScene>("res://scenes/player.tscn");
        var player = playerScene.Instantiate<Node2D>();
        player.Name = "Player";
        player.Position = new Vector2(200, 400);
        root.AddChild(player);

        var bossContainer = new Node2D();
        bossContainer.Name = "BossContainer";
        bossContainer.Position = new Vector2(900, 400);
        root.AddChild(bossContainer);

        var hudScene = GD.Load<PackedScene>("res://scenes/hud.tscn");
        var hud = hudScene.Instantiate();
        hud.Name = "HUD";
        root.AddChild(hud);

        root.SetScript(GD.Load("res://scripts/BossArenaScene.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/boss_arena.tscn");
    }
}
