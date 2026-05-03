using Godot;

public partial class Lock : StaticBody2D
{
  [Export]
  public Unlockable Unlockable { get; private set; }

  public override void _Ready()
  {
    Unlockable.SomethingUnlockedMe += OnSomethingUnlockedMe;
  }

  ~Lock()
  {
    Unlockable.SomethingUnlockedMe -= OnSomethingUnlockedMe;
  }

  private void OnSomethingUnlockedMe() => QueueFree();
}