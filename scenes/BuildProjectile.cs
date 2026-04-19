using Godot;

public partial class BuildProjectile : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: projectile");

        var temp = new Node();
        var root = new Area2D();
        root.Name = "Projectile";
        root.CollisionLayer = 4; // layer 3 = projectiles
        root.CollisionMask = 3;  // layers 1+2 = player+enemies
        temp.AddChild(root);

        var sprite = new Sprite2D();
        sprite.Name = "Sprite2D";
        sprite.Scale = new Vector2(0.3f, 0.3f);
        root.AddChild(sprite);

        var collision = new CollisionShape2D();
        collision.Name = "CollisionShape2D";
        var rect = new RectangleShape2D();
        rect.Size = new Vector2(12, 6);
        collision.Shape = rect;
        root.AddChild(collision);

        var notifier = new VisibleOnScreenNotifier2D();
        notifier.Name = "VisibleOnScreenNotifier2D";
        notifier.Rect = new Rect2(-8, -4, 16, 8);
        root.AddChild(notifier);

        root.SetScript(GD.Load("res://scripts/ProjectileController.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/projectile.tscn");
    }
}
