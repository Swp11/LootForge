using Godot;

public partial class BuildBossVoidWraith : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: boss_void_wraith");

        var temp = new Node();
        var root = new CharacterBody2D();
        root.Name = "Boss_VoidWraith";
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
        capsule.Radius = 35.0f;
        capsule.Height = 90.0f;
        collision.Shape = capsule;
        root.AddChild(collision);

        var hurtBox = new Area2D();
        hurtBox.Name = "HurtBox";
        hurtBox.CollisionLayer = 0;
        hurtBox.CollisionMask = 1 | 4;
        var hurtShape = new CollisionShape2D();
        hurtShape.Name = "CollisionShape2D";
        var hurtRect = new RectangleShape2D();
        hurtRect.Size = new Vector2(70, 100);
        hurtShape.Shape = hurtRect;
        hurtBox.AddChild(hurtShape);
        root.AddChild(hurtBox);

        var cloneContainer = new Node2D();
        cloneContainer.Name = "CloneContainer";
        root.AddChild(cloneContainer);

        root.SetScript(GD.Load("res://scripts/BossVoidWraith.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/boss_void_wraith.tscn");
    }
}
