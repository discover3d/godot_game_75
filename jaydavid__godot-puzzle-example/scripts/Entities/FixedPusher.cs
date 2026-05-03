using System.Linq;
using Godot;

public partial class FixedPusher : Area2D
{
  [Export]
  public Vector2 PushDirection { get; private set; }

  [Export]
  public float PushSpeed { get; private set; } = 7f;

  private Vector2? _pushAmount;
  public Vector2 PushAmount => _pushAmount ?? (_pushAmount = PushDirection.Normalized() * Constants.Environment.Grid.TileSize).Value;

  public override void _Ready()
  {
    AreaEntered += OnAreaEntered;
    AreaExited += OnAreaExited;
  }

  public override void _PhysicsProcess(double delta)
  {
    var areas = GetOverlappingAreas();
    var pushables = areas.Where(a => a is Pushable).Select(a => a as Pushable).ToList();
    var deltaPush = PushAmount * (float)delta * PushSpeed;
    pushables.ForEach(p => p.Push(deltaPush));
  }

  ~FixedPusher()
  {
    AreaEntered -= OnAreaEntered;
    AreaExited -= OnAreaExited;
  }

  private void OnAreaEntered(Area2D area)
  {
    if (area is not SettleToGridTile settler) return;
    settler.Deactivate();
  }

  private void OnAreaExited(Area2D area)
  {
    if (area is not SettleToGridTile settler) return;
    settler.Activate();
  }
}
