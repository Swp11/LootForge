using Godot;

public partial class BuildBossIronSentinel : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: boss_iron_sentinel");

        var temp = new Node();
        var root = new CharacterBody2D();
        root.Name = "Boss_IronSentinel";
        root.CollisionLayer = 2;
        root.CollisionMask = 1 | 4;
        temp.AddChild(root);

        var sprite = new Sprite2D();
        sprite.Name = "Sprite2D";
        sprite.Scale = new Vector2(2.0f, 2.0f);
        root.AddChild(sprite);

        var shieldSprite = new Sprite2D();
        shieldSprite.Name = "ShieldSprite";
        shieldSprite.Position = new Vector2(60, 0);
        root.AddChild(shieldSprite);

        var anim = new AnimationPlayer();
        anim.Name = "AnimationPlayer";
        root.AddChild(anim);

        var collision = new CollisionShape2D();
        collision.Name = "CollisionShape2D";
        var capsule = new CapsuleShape2D();
        capsule.Radius = 45.0f;
        capsule.Height = 110.0f;
        collision.Shape = capsule;
        root.AddChild(collision);

        var hurtBox = new Area2D();
        hurtBox.Name = "HurtBox";
        hurtBox.CollisionLayer = 0;
        hurtBox.CollisionMask = 1 | 4;
        var hurtShape = new CollisionShape2D();
        hurtShape.Name = "CollisionShape2D";
        var hurtRect = new RectangleShape2D();
        hurtRect.Size = new Vector2(90, 120);
        hurtShape.Shape = hurtRect;
        hurtBox.AddChild(hurtShape);
        root.AddChild(hurtBox);

        var missileSpawner = new Node2D();
        missileSpawner.Name = "MissileSpawner";
        root.AddChild(missileSpawner);

        root.SetScript(GD.Load("res://scripts/BossIronSentinel.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/boss_iron_sentinel.tscn");
    }
}
