using Godot;

public partial class Player : CharacterBody2D
{
  [Export]
  public GridBasedMovement Movement { get; private set; }

  [Export]
  public Pusher Pusher { get; private set; }

  [Export]
  public Pushable Pushable { get; private set; }

  public override void _Ready()
  {
    Movement.MovementRegistered += OnMovementRegistered;
    Pushable.PushRegistered += OnPushRegistered;
  }

  ~Player()
  {
    Movement.MovementRegistered -= OnMovementRegistered;
    Pushable.PushRegistered -= OnPushRegistered;
  }

  private void OnMovementRegistered(Vector2 amount) => this.HandleMovement(Pusher, amount);
  private void OnPushRegistered(Vector2 amount) => this.HandleMovement(Pusher, amount);
}
