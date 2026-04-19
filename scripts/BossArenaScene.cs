using Godot;

public partial class BossArenaScene : Node2D
{
    [Export] public string BossId { get; set; } = "";

    private Node2D _bossContainer = null!;
    private PlayerController _player = null!;
    private BossController? _boss;

    public override void _Ready()
    {
        _bossContainer = GetNode<Node2D>("BossContainer");
        _player = GetNode<PlayerController>("Player");
        SpawnBoss();
    }

    private void SpawnBoss()
    {
    }

    private void OnBossDefeated()
    {
        ArtifactManager.Instance.UnlockArtifact(BossId);
        GameManager.Instance.TransitionTo(GameManager.GameState.Forge);
    }
}
