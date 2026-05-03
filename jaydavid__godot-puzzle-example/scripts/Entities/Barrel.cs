using Godot;

public partial class Barrel : RigidBody2D
{
  [Export]
  public Pusher Pusher { get; private set; }

  [Export]
  public Pushable Pushable { get; private set; }

  public override void _Ready()
  {
    Pushable.PushRegistered += OnPushRegistered;
  }

  ~Barrel()
  {
    Pushable.PushRegistered -= OnPushRegistered;
  }

  private void OnPushRegistered(Vector2 amount) => this.HandleMovement(Pusher, amount);
}