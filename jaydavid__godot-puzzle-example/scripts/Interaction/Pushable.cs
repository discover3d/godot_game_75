using System.Linq;
using Godot;

public partial class Pushable : Area2D
{
  [Signal]
  public delegate void PushRegisteredEventHandler(Vector2 movement);

  public void Push(Vector2 amount)
  {
    EmitSignal(SignalName.PushRegistered, amount);
  }
}
