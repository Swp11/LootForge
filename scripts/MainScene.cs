using Godot;

public partial class MainScene : Node2D
{
    public override void _Ready()
    {
        GameManager.Instance.StateChanged += OnStateChanged;
    }

    private void OnStateChanged(GameManager.GameState newState)
    {
    }
}
