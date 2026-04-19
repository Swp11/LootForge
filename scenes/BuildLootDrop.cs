using Godot;

public partial class BuildLootDrop : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: loot_drop");

        var temp = new Node();
        var root = new Area2D();
        root.Name = "LootDrop";
        root.CollisionLayer = 8; // layer 4 = pickups
        root.CollisionMask = 1;  // layer 1 = player
        temp.AddChild(root);

        var sprite = new Sprite2D();
        sprite.Name = "Sprite2D";
        root.AddChild(sprite);

        var collision = new CollisionShape2D();
        collision.Name = "CollisionShape2D";
        var circle = new CircleShape2D();
        circle.Radius = 12.0f;
        collision.Shape = circle;
        root.AddChild(collision);

        var label = new Label();
        label.Name = "NamePopup";
        label.Position = new Vector2(-20, -30);
        label.Text = "";
        root.AddChild(label);

        root.SetScript(GD.Load("res://scripts/LootDrop.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/loot_drop.tscn");
    }
}
