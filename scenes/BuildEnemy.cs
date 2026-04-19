using Godot;

public partial class BuildEnemy : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: enemy");

        var temp = new Node();
        var root = new CharacterBody2D();
        root.Name = "Enemy";
        root.CollisionLayer = 2; // enemies layer
        root.CollisionMask = 1 | 4 | 16; // player + projectiles + environment
        temp.AddChild(root);

        var sprite = new Sprite2D();
        sprite.Name = "Sprite2D";
        root.AddChild(sprite);

        var anim = new AnimationPlayer();
        anim.Name = "AnimationPlayer";
        root.AddChild(anim);

        var collision = new CollisionShape2D();
        collision.Name = "CollisionShape2D";
        var capsule = new CapsuleShape2D();
        capsule.Radius = 16.0f;
        capsule.Height = 48.0f;
        collision.Shape = capsule;
        root.AddChild(collision);

        var hurtBox = new Area2D();
        hurtBox.Name = "HurtBox";
        hurtBox.CollisionLayer = 0;
        hurtBox.CollisionMask = 1 | 4; // player + player projectiles
        var hurtShape = new CollisionShape2D();
        hurtShape.Name = "CollisionShape2D";
        var hurtRect = new RectangleShape2D();
        hurtRect.Size = new Vector2(36, 56);
        hurtShape.Shape = hurtRect;
        hurtBox.AddChild(hurtShape);
        root.AddChild(hurtBox);

        var atkBox = new Area2D();
        atkBox.Name = "AttackHitBox";
        atkBox.CollisionLayer = 0;
        atkBox.CollisionMask = 1; // player
        atkBox.Position = new Vector2(-40, 0);
        var atkShape = new CollisionShape2D();
        atkShape.Name = "CollisionShape2D";
        var atkRect = new RectangleShape2D();
        atkRect.Size = new Vector2(40, 40);
        atkShape.Shape = atkRect;
        atkBox.AddChild(atkShape);
        root.AddChild(atkBox);

        root.SetScript(GD.Load("res://scripts/EnemyController.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/enemy.tscn");
    }
}
