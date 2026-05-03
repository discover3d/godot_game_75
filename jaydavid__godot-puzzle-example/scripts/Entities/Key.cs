using Godot;

public partial class Key : RigidBody2D
{
  [Export]
  public Pusher Pusher { get; private set; }

  [Export]
  public Pushable Pushable { get; private set; }

  [Export]
  public Unlocker Unlocker { get; private set; }

  public override void _Ready()
  {
    Pushable.PushRegistered += OnPushRegistered;
    Unlocker.UnlockedSomething += OnUnlockedSomething;
  }

  ~Key()
  {
    Pushable.PushRegistered -= OnPushRegistered;
    Unlocker.UnlockedSomething -= OnUnlockedSomething;
  }

  private void OnPushRegistered(Vector2 amount) => this.HandleMovement(Pusher, amount);
  private void OnUnlockedSomething() => QueueFree();
}