using Godot;

public partial class BossRustGolem : BossController
{
    [Export] public PackedScene SlagHazardScene { get; set; } = null!;

    private Node2D _slagSpawner = null!;
    private float _slamCooldown = 3.0f;
    private float _slamTimer = 0f;
    private bool _inPause = false;

    protected override void OnBossReady()
    {
        _slagSpawner = GetNode<Node2D>("SlagSpawner");
    }

    protected override void Phase1Pattern(float delta)
    {
        _slamTimer += delta;
        if (_slamTimer >= _slamCooldown && !_inPause)
        {
            PerformSlam();
            _slamTimer = 0f;
        }
    }

    protected override void Phase2Pattern(float delta)
    {
        Phase1Pattern(delta);
        SpawnSlagHazards();
    }

    protected override void Phase3Pattern(float delta)
    {
        _slamCooldown = 1.8f;
        Phase2Pattern(delta);
    }

    protected override void OnPhaseTransition(int newPhase)
    {
        if (newPhase == 2) SpawnSlagHazards();
    }

    private void PerformSlam()
    {
    }

    private void SpawnSlagHazards()
    {
    }
}
