using Godot;

public partial class SpireScene : Node2D
{
    [Export] public int CurrentFloor { get; private set; } = 1;

    private Node2D _floorContainer = null!;
    private PlayerController _player = null!;

    public override void _Ready()
    {
        _floorContainer = GetNode<Node2D>("FloorContainer");
        _player = GetNode<PlayerController>("Player");
        GenerateFloor(CurrentFloor);
    }

    private void GenerateFloor(int floor)
    {
    }

    public void AdvanceFloor()
    {
        CurrentFloor++;
        GenerateFloor(CurrentFloor);
    }

    private float GetDifficultyScale() => 1.0f + (CurrentFloor / 10) * 0.15f;
}
