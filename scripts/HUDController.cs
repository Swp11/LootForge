using Godot;
using System.Collections.Generic;

public partial class HUDController : CanvasLayer
{
    [Export] public ProgressBar HealthBar { get; set; } = null!;
    [Export] public ProgressBar XPBar { get; set; } = null!;
    [Export] public Label MaterialCounter { get; set; } = null!;
    [Export] public VBoxContainer LootFeed { get; set; } = null!;
    [Export] public HBoxContainer SkillBar { get; set; } = null!;

    private Queue<string> _lootFeedQueue = new();
    private const int MaxFeedEntries = 8;

    public override void _Ready()
    {
        LootManager.Instance.LootDropped += OnLootDropped;
    }

    public void ConnectPlayer(PlayerController player)
    {
        player.HealthChanged += OnHealthChanged;
    }

    private void OnHealthChanged(int current, int max)
    {
        if (HealthBar != null)
        {
            HealthBar.MaxValue = max;
            HealthBar.Value = current;
        }
    }

    private void OnLootDropped(string itemName, int quantity, int rarity)
    {
    }

    public void UpdateSkillCooldowns(float[] cooldowns, float[] maxCooldowns)
    {
    }

    private void AddLootFeedEntry(string text)
    {
    }
}
