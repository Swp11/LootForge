using Godot;

public abstract partial class BossController : CharacterBody2D
{
    [Signal] public delegate void PhaseChangedEventHandler(int phase);
    [Signal] public delegate void DiedEventHandler();
    [Signal] public delegate void DamageTakenEventHandler(int amount, int remaining);

    [Export] public int MaxHealth = 1000;
    [Export] public string BossName { get; set; } = "Boss";

    public int CurrentHealth { get; protected set; }
    public int CurrentPhase { get; protected set; } = 1;

    protected AnimationPlayer Anim = null!;
    protected Sprite2D Sprite = null!;
    protected Area2D HurtBox = null!;

    protected float PhaseTimer = 0f;
    protected bool IsAttacking = false;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
        Anim = GetNode<AnimationPlayer>("AnimationPlayer");
        Sprite = GetNode<Sprite2D>("Sprite2D");
        HurtBox = GetNode<Area2D>("HurtBox");
        HurtBox.AreaEntered += OnHurtEntered;
        OnBossReady();
    }

    protected virtual void OnBossReady() { }

    public override void _PhysicsProcess(double delta)
    {
        PhaseTimer += (float)delta;
        switch (CurrentPhase)
        {
            case 1: Phase1Pattern((float)delta); break;
            case 2: Phase2Pattern((float)delta); break;
            case 3: Phase3Pattern((float)delta); break;
        }
    }

    protected virtual void Phase1Pattern(float delta) { }
    protected virtual void Phase2Pattern(float delta) { }
    protected virtual void Phase3Pattern(float delta) { }

    public void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
        EmitSignal(SignalName.DamageTaken, amount, CurrentHealth);
        CheckPhaseTransition();
        if (CurrentHealth <= 0) Die();
    }

    private void CheckPhaseTransition()
    {
        float pct = (float)CurrentHealth / MaxHealth;
        int newPhase = pct > 0.66f ? 1 : pct > 0.33f ? 2 : 3;
        if (newPhase != CurrentPhase)
        {
            CurrentPhase = newPhase;
            PhaseTimer = 0f;
            EmitSignal(SignalName.PhaseChanged, CurrentPhase);
            OnPhaseTransition(CurrentPhase);
        }
    }

    protected virtual void OnPhaseTransition(int newPhase) { }

    protected virtual void Die()
    {
        EmitSignal(SignalName.Died);
    }

    private void OnHurtEntered(Area2D area)
    {
    }
}
