using Godot;
using System;

public partial class SaveManager : Node
{
    [Signal] public delegate void GameSavedEventHandler();
    [Signal] public delegate void GameLoadedEventHandler();

    public static SaveManager Instance { get; private set; } = null!;

    private const string SavePath = "user://lootforge_save.json";
    private const int MaxOfflineHours = 12;

    public override void _Ready()
    {
        Instance = this;
    }

    public void Save()
    {
    }

    public void Load()
    {
    }

    public TimeSpan GetOfflineDelta()
    {
        return TimeSpan.Zero;
    }

    public void ApplyOfflineProgress(TimeSpan delta)
    {
    }
}
