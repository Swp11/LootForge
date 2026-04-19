using Godot;

public partial class BossIronSentinel : BossController
{
    [Export] public PackedScene MissileScene { get; set; } = null!;

    private Sprite2D _shieldSprite = null!;
    private Node2D _missileSpawner = null!;
    private bool _shieldUp = true;
    private float _cycleTimer = 0f;
    private float _shieldDuration = 3.0f;
    private float _volleyDuration = 2.0f;
    private float _ventDuration = 1.5f;
    private enum CycleState { Shield, Volley, Vent }
    private CycleState _cycleState = CycleState.Shield;

    protected override void OnBossReady()
    {
        _shieldSprite = GetNode<Sprite2D>("ShieldSprite");
        _missileSpawner = GetNode<Node2D>("MissileSpawner");
    }

    protected override void Phase1Pattern(float delta)
    {
        _cycleTimer += delta;
        UpdateCycle();
    }

    protected override void Phase2Pattern(float delta)
    {
        _shieldUp = false;
        _shieldSprite.Visible = false;
        FireMissilesRapid(delta);
    }

    protected override void Phase3Pattern(float delta)
    {
        _volleyDuration = 1.0f;
        Phase1Pattern(delta);
    }

    protected override void OnPhaseTransition(int newPhase)
    {
        if (newPhase == 2)
        {
            _shieldUp = false;
            _shieldSprite.Visible = false;
        }
    }

    private void UpdateCycle()
    {
    }

    private void FireMissileVolley()
    {
    }

    private void FireMissilesRapid(float delta)
    {
    }
}
