using System.Linq;
using Godot;

public partial class Unlocker : Area2D
{
  [Signal]
  public delegate void UnlockedSomethingEventHandler();

  public override void _Ready()
  {
    AreaEntered += OnAreaEntered;
  }

  private void OnAreaEntered(Area2D area)
  {
    if (area is Unlockable)
      EmitSignal(SignalName.UnlockedSomething);
  }
}
