using Godot;

public partial class GridBasedMovement : Node2D
{
	[Signal]
	public delegate void MovementRegisteredEventHandler(Vector2 movement);

	public readonly Vector2 MovementUp = Vector2.Up * Constants.Environment.Grid.TileSize;
	public readonly Vector2 MovementDown = Vector2.Down * Constants.Environment.Grid.TileSize;
	public readonly Vector2 MovementLeft = Vector2.Left * Constants.Environment.Grid.TileSize;
	public readonly Vector2 MovementRight = Vector2.Right * Constants.Environment.Grid.TileSize;

	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsActionJustPressed(Constants.Input.Movement.Up))
			EmitSignal(SignalName.MovementRegistered, MovementUp);
		else if (Input.IsActionJustPressed(Constants.Input.Movement.Down))
			EmitSignal(SignalName.MovementRegistered, MovementDown);
		else if (Input.IsActionJustPressed(Constants.Input.Movement.Left))
			EmitSignal(SignalName.MovementRegistered, MovementLeft);
		else if (Input.IsActionJustPressed(Constants.Input.Movement.Right))
			EmitSignal(SignalName.MovementRegistered, MovementRight);
	}
}
