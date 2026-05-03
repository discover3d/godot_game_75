using Godot;

public partial class SettleToGridTile : Area2D
{
  [Export]
  public PhysicsBody2D Target { get; private set; }

  private int _deactivationRequests = 0;

  public void Activate() => _deactivationRequests--;
  public void Deactivate() => _deactivationRequests++;

  public override void _PhysicsProcess(double delta)
  {
    if (_deactivationRequests > 0) return;

    var location = Target.Position;
    var tileSize = Constants.Environment.Grid.TileSize;
    var roundX = location.X + tileSize / 2;
    roundX -= roundX % tileSize;
    var roundY = location.Y + tileSize / 2;
    roundY -= roundY % tileSize;
    Target.Position = new Vector2(roundX, roundY);
    Target.Rotation = 0;
  }
}
