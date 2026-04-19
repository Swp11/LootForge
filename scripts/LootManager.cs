using Godot;
using System.Collections.Generic;

public partial class LootManager : Node
{
    public enum Rarity { Common, Refined, Exotic, Ancient, Celestial }

    [Signal] public delegate void LootDroppedEventHandler(string itemName, int quantity, int rarity);

    public static LootManager Instance { get; private set; } = null!;

    private Dictionary<string, List<DropEntry>> _dropTables = new();

    public override void _Ready()
    {
        Instance = this;
        InitializeDropTables();
    }

    private void InitializeDropTables()
    {
    }

    public void RollDrops(string monsterType, bool isOffline = false)
    {
    }

    public List<(string itemId, int quantity)> RollOfflineDrops(string zone, TimeSpan duration)
    {
        return new();
    }

    public record DropEntry(string ItemId, float Chance, Rarity ItemRarity, int MinQty, int MaxQty);
}
