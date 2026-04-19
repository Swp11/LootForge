using Godot;

public partial class LootDrop : Area2D
{
    [Signal] public delegate void CollectedEventHandler(string itemId, int quantity);

    [Export] public string ItemId { get; set; } = "";
    [Export] public int Quantity { get; set; } = 1;
    [Export] public LootManager.Rarity ItemRarity { get; set; } = LootManager.Rarity.Common;

    private float _aliveTime = 0f;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        _aliveTime += (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (_aliveTime < 0.1f) return;
        if (body is PlayerController)
        {
            EmitSignal(SignalName.Collected, ItemId, Quantity);
            QueueFree();
        }
    }
}
