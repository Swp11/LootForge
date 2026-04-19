using Godot;

public partial class DungeonScene : Node2D
{
    [Signal] public delegate void RoomClearedEventHandler(int roomIndex);
    [Signal] public delegate void DungeonCompletedEventHandler();

    [Export] public string DungeonId { get; set; } = "";

    private int _currentRoom = 0;
    private Node2D _roomContainer = null!;

    public override void _Ready()
    {
        _roomContainer = GetNode<Node2D>("RoomContainer");
        if (!ArtifactManager.Instance.CanEnterDungeon(DungeonId))
        {
            GD.PushWarning($"Missing artifact to enter dungeon: {DungeonId}");
            GameManager.Instance.TransitionTo(GameManager.GameState.Farming);
        }
    }

    public void AdvanceRoom()
    {
    }

    private void LoadRoom(int index)
    {
    }
}
