using Godot;

public partial class ProjectileController : Area2D
{
    [Signal] public delegate void HitTargetEventHandler(Node2D target);

    [Export] public float Speed = 300.0f;
    [Export] public int Damage = 10;
    [Export] public bool IsPlayerProjectile = true;

    private Vector2 _direction = Vector2.Right;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        var notifier = GetNodeOrNull<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D");
        if (notifier != null)
            notifier.ScreenExited += OnScreenExited;
    }

    public void Launch(Vector2 direction, int damage, bool isPlayerProjectile = true)
    {
        _direction = direction.Normalized();
        Damage = damage;
        IsPlayerProjectile = isPlayerProjectile;
    }

    public override void _Process(double delta)
    {
        Position += _direction * Speed * (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
    }

    private void OnScreenExited()
    {
        QueueFree();
    }
}
