using Godot;
using System.Collections.Generic;

public partial class WaveSpawner : Node2D
{
    [Signal] public delegate void WaveStartedEventHandler(int waveNumber);
    [Signal] public delegate void WaveClearedEventHandler();
    [Signal] public delegate void AllWavesCompleteEventHandler();

    [Export] public PackedScene EnemyScene { get; set; } = null!;
    [Export] public float SpawnX = 1400f;
    [Export] public float SpawnYMin = 300f;
    [Export] public float SpawnYMax = 500f;

    private int _currentWave = 0;
    private int _enemiesAlive = 0;
    private List<WaveData> _waves = new();

    public override void _Ready()
    {
        InitializeWaves();
    }

    private void InitializeWaves()
    {
    }

    public void StartNextWave()
    {
    }

    private void SpawnEnemy(string type)
    {
    }

    private void OnEnemyDied(EnemyController enemy)
    {
    }
}
