using Godot;

public partial class GameManager : Node
{
    public enum GameState { MainMenu, Farming, Dungeon, Forge, Spire }

    [Signal] public delegate void StateChangedEventHandler(GameState newState);
    [Signal] public delegate void SceneTransitionRequestedEventHandler(string scenePath);

    public GameState CurrentState { get; private set; } = GameState.MainMenu;
    public string SelectedFarmingZone { get; set; } = "zone_1";

    public static GameManager Instance { get; private set; } = null!;

    public override void _Ready()
    {
        Instance = this;
    }

    public void TransitionTo(GameState state)
    {
    }

    public void OpenForge()
    {
    }

    public void ReturnToFarming()
    {
    }

    public void EnterDungeon(string dungeonId)
    {
    }
}
