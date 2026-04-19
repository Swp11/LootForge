using Godot;

public partial class FarmingScene : Node2D
{
    [Signal] public delegate void WaveCompletedEventHandler(int waveNumber);
    [Signal] public delegate void ZoneAdvancedEventHandler(string newZone);

    [Export] public PackedScene EnemyScene { get; set; } = null!;
    [Export] public PackedScene LootDropScene { get; set; } = null!;
    [Export] public Node2D ProjectileContainer { get; set; } = null!;

    private WaveSpawner _waveSpawner = null!;
    private PlayerController _player = null!;

    public override void _Ready()
    {
        _waveSpawner = GetNode<WaveSpawner>("WaveSpawner");
        _player = GetNode<PlayerController>("Player");
        _waveSpawner.WaveCleared += OnWaveCleared;

        var offlineDelta = SaveManager.Instance.GetOfflineDelta();
        if (offlineDelta.TotalSeconds > 0)
            SaveManager.Instance.ApplyOfflineProgress(offlineDelta);
    }

    private void OnWaveCleared()
    {
    }

    private void SpawnLootDrop(Vector2 position, string itemId, int quantity)
    {
    }
}
