using Godot;

public partial class BuildPlayer : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: player");

        var temp = new Node();
        var root = new CharacterBody2D();
        root.Name = "Player";
        root.CollisionLayer = 1; // player layer
        root.CollisionMask = 2 | 4 | 16; // enemies + projectiles + environment
        temp.AddChild(root);

        var sprite = new Sprite2D();
        sprite.Name = "Sprite2D";
        sprite.Scale = new Vector2(1.0f, 1.0f);
        root.AddChild(sprite);

        var anim = new AnimationPlayer();
        anim.Name = "AnimationPlayer";
        root.AddChild(anim);

        var collision = new CollisionShape2D();
        collision.Name = "CollisionShape2D";
        var capsule = new CapsuleShape2D();
        capsule.Radius = 20.0f;
        capsule.Height = 60.0f;
        collision.Shape = capsule;
        root.AddChild(collision);

        var hurtBox = new Area2D();
        hurtBox.Name = "HurtBox";
        hurtBox.CollisionLayer = 0;
        hurtBox.CollisionMask = 2 | 4; // enemies + projectiles
        var hurtShape = new CollisionShape2D();
        hurtShape.Name = "CollisionShape2D";
        var hurtRect = new RectangleShape2D();
        hurtRect.Size = new Vector2(40, 70);
        hurtShape.Shape = hurtRect;
        hurtBox.AddChild(hurtShape);
        root.AddChild(hurtBox);

        var attackBox = new Area2D();
        attackBox.Name = "AttackHitBox";
        attackBox.CollisionLayer = 0;
        attackBox.CollisionMask = 2; // enemies
        attackBox.Position = new Vector2(50, 0);
        var atkShape = new CollisionShape2D();
        atkShape.Name = "CollisionShape2D";
        var atkRect = new RectangleShape2D();
        atkRect.Size = new Vector2(60, 50);
        atkShape.Shape = atkRect;
        attackBox.AddChild(atkShape);
        root.AddChild(attackBox);

        root.SetScript(GD.Load("res://scripts/PlayerController.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/player.tscn");
    }
}
