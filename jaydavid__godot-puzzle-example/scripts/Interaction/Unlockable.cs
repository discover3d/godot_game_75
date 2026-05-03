using System.Linq;
using Godot;

public partial class Unlockable : Area2D
{
  [Signal]
  public delegate void SomethingUnlockedMeEventHandler();

  public override void _Ready()
  {
    AreaEntered += OnAreaEntered;
  }

  private void OnAreaEntered(Area2D area)
  {
    if (area is Unlocker)
      EmitSignal(SignalName.SomethingUnlockedMe);
  }
}
