using Godot;

public partial class BuildBossRustGolem : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: boss_rust_golem");

        var temp = new Node();
        var root = new CharacterBody2D();
        root.Name = "Boss_RustGolem";
        root.CollisionLayer = 2;
        root.CollisionMask = 1 | 4;
        temp.AddChild(root);

        var sprite = new Sprite2D();
        sprite.Name = "Sprite2D";
        sprite.Scale = new Vector2(2.0f, 2.0f);
        root.AddChild(sprite);

        var anim = new AnimationPlayer();
        anim.Name = "AnimationPlayer";
        root.AddChild(anim);

        var collision = new CollisionShape2D();
        collision.Name = "CollisionShape2D";
        var capsule = new CapsuleShape2D();
        capsule.Radius = 40.0f;
        capsule.Height = 100.0f;
        collision.Shape = capsule;
        root.AddChild(collision);

        var hurtBox = new Area2D();
        hurtBox.Name = "HurtBox";
        hurtBox.CollisionLayer = 0;
        hurtBox.CollisionMask = 1 | 4;
        var hurtShape = new CollisionShape2D();
        hurtShape.Name = "CollisionShape2D";
        var hurtRect = new RectangleShape2D();
        hurtRect.Size = new Vector2(80, 120);
        hurtShape.Shape = hurtRect;
        hurtBox.AddChild(hurtShape);
        root.AddChild(hurtBox);

        var slagSpawner = new Node2D();
        slagSpawner.Name = "SlagSpawner";
        root.AddChild(slagSpawner);

        root.SetScript(GD.Load("res://scripts/BossRustGolem.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/boss_rust_golem.tscn");
    }
}
