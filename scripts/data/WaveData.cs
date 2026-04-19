using System.Collections.Generic;

public record WaveData(
    int WaveNumber,
    List<(string EnemyType, int Count)> Enemies,
    float SpawnInterval,
    bool HasElite
);
