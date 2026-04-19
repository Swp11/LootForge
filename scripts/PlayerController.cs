using Godot;

public partial class PlayerController : CharacterBody2D
{
    [Signal] public delegate void HealthChangedEventHandler(int current, int max);
    [Signal] public delegate void DiedEventHandler();
    [Signal] public delegate void SkillUsedEventHandler(int slot);

    [Export] public int MaxHealth = 100;
    [Export] public int AttackPower = 10;
    [Export] public float AttackSpeed = 1.0f;
    [Export] public float Defense = 5.0f;
    [Export] public float MoveSpeed = 150.0f;

    public int CurrentHealth { get; private set; }

    private AnimationPlayer _anim = null!;
    private Sprite2D _sprite = null!;
    private Area2D _hurtBox = null!;
    private Area2D _attackHitBox = null!;

    private float[] _skillCooldowns = new float[4];
    private float[] _skillMaxCooldowns = { 0.8f, 2.0f, 3.0f, 5.0f };
    private float _autoAttackTimer = 0f;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
        _anim = GetNode<AnimationPlayer>("AnimationPlayer");
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _hurtBox = GetNode<Area2D>("HurtBox");
        _attackHitBox = GetNode<Area2D>("AttackHitBox");
        _hurtBox.AreaEntered += OnHurtEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        HandleAutoAttack((float)delta);
        HandleSkillInput();
    }

    private void HandleAutoAttack(float delta)
    {
    }

    private void HandleSkillInput()
    {
    }

    public void TakeDamage(int amount)
    {
    }

    public void UseSkill(int slot)
    {
    }

    private void OnHurtEntered(Area2D area)
    {
    }
}
