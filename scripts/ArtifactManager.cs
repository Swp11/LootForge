using Godot;
using System.Collections.Generic;

public partial class ArtifactManager : Node
{
    [Signal] public delegate void ArtifactUnlockedEventHandler(string artifactId);
    [Signal] public delegate void DungeonUnlockedEventHandler(string dungeonId);

    public static ArtifactManager Instance { get; private set; } = null!;

    private HashSet<string> _unlockedArtifacts = new();
    private Dictionary<string, ArtifactData> _artifacts = new();

    public override void _Ready()
    {
        Instance = this;
        InitializeArtifacts();
    }

    private void InitializeArtifacts()
    {
    }

    public bool HasArtifact(string artifactId) => _unlockedArtifacts.Contains(artifactId);

    public bool CanEnterDungeon(string dungeonId)
    {
        return false;
    }

    public void UnlockArtifact(string artifactId)
    {
    }

    public float GetBonusMultiplier(string stat)
    {
        return 1.0f;
    }

    public record ArtifactData(string Id, string Name, string UnlocksDungeon, string StatBonus, float BonusValue);
}
