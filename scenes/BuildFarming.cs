using Godot;

public partial class BuildFarming : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: farming");

        var temp = new Node();
        var root = new Node2D();
        root.Name = "Farming";
        temp.AddChild(root);

        // Background sprite (no deprecated ParallaxBackground)
        var bg = new Sprite2D();
        bg.Name = "Background";
        bg.ZIndex = -10;
        root.AddChild(bg);

        // Ground
        var ground = new StaticBody2D();
        ground.Name = "Ground";
        ground.Position = new Vector2(640, 530);
        ground.CollisionLayer = 16;
        var groundCollision = new CollisionShape2D();
        var groundRect = new RectangleShape2D();
        groundRect.Size = new Vector2(4000, 40);
        groundCollision.Shape = groundRect;
        ground.AddChild(groundCollision);
        root.AddChild(ground);

        // Player
        var playerScene = GD.Load<PackedScene>("res://scenes/player.tscn");
        var player = playerScene.Instantiate<Node2D>();
        player.Name = "Player";
        player.Position = new Vector2(200, 480);
        root.AddChild(player);

        // Wave spawner (script assigned at runtime by FarmingScene)
        var waveSpawner = new Node2D();
        waveSpawner.Name = "WaveSpawner";
        root.AddChild(waveSpawner);

        // Projectile container
        var projectileContainer = new Node2D();
        projectileContainer.Name = "ProjectileContainer";
        root.AddChild(projectileContainer);

        // HUD
        var hudScene = GD.Load<PackedScene>("res://scenes/hud.tscn");
        var hud = hudScene.Instantiate();
        hud.Name = "HUD";
        root.AddChild(hud);

        root.SetScript(GD.Load("res://scripts/FarmingScene.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/farming.tscn");
    }
}
