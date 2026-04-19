using Godot;

public partial class BossVoidWraith : BossController
{
    [Export] public PackedScene CloneScene { get; set; } = null!;

    private Node2D _cloneContainer = null!;
    private float _blinkTimer = 0f;
    private float _blinkInterval = 2.0f;
    private int _blinkStep = 0;
    private bool _clonesActive = false;

    protected override void OnBossReady()
    {
        _cloneContainer = GetNode<Node2D>("CloneContainer");
    }

    protected override void Phase1Pattern(float delta)
    {
        _blinkTimer += delta;
        if (_blinkTimer >= _blinkInterval)
        {
            ExecuteBlinkSequence();
            _blinkTimer = 0f;
        }
    }

    protected override void Phase2Pattern(float delta)
    {
        if (!_clonesActive) SpawnClones();
        Phase1Pattern(delta);
    }

    protected override void Phase3Pattern(float delta)
    {
        _blinkInterval = 1.2f;
        Phase2Pattern(delta);
    }

    protected override void OnPhaseTransition(int newPhase)
    {
        if (newPhase == 2) SpawnClones();
    }

    private void ExecuteBlinkSequence()
    {
    }

    private void SpawnClones()
    {
        _clonesActive = true;
    }

    public void DestroyClones()
    {
        _clonesActive = false;
    }
}
