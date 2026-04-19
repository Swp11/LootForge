using Godot;

public partial class EnemyController : CharacterBody2D
{
    public enum EnemyType { Skeleton, Goblin, Wraith, Troll }

    [Signal] public delegate void DiedEventHandler(EnemyController enemy);
    [Signal] public delegate void DamageDealtEventHandler(int amount);

    [Export] public EnemyType Type = EnemyType.Skeleton;
    [Export] public int MaxHealth = 30;
    [Export] public int AttackPower = 5;
    [Export] public float MoveSpeed = 60.0f;
    [Export] public bool IsRanged = false;
    [Export] public float AttackRange = 80.0f;
    [Export] public PackedScene? ProjectileScene { get; set; }

    public int CurrentHealth { get; private set; }

    private AnimationPlayer _anim = null!;
    private Sprite2D _sprite = null!;
    private Area2D _hurtBox = null!;
    private PlayerController? _target;
    private float _attackTimer = 0f;
    private float _attackCooldown = 1.5f;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
        _anim = GetNode<AnimationPlayer>("AnimationPlayer");
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _hurtBox = GetNode<Area2D>("HurtBox");
        _hurtBox.AreaEntered += OnHurtEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        FindTarget();
        MoveTowardTarget((float)delta);
        HandleAttack((float)delta);
    }

    private void FindTarget()
    {
    }

    private void MoveTowardTarget(float delta)
    {
    }

    private void HandleAttack(float delta)
    {
    }

    public void TakeDamage(int amount)
    {
    }

    private void OnHurtEntered(Area2D area)
    {
    }

    private void Die()
    {
    }
}
