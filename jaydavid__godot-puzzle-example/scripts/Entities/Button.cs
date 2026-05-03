using Godot;

public partial class Button : Area2D
{
  [Signal]
  public delegate void ButtonPressedChangedEventHandler(bool pressed);

  [Export]
  public Sprite2D UnpressedSprite { get; private set; }

  [Export]
  public Sprite2D DepressedSprite { get; private set; }

  public override void _Ready()
  {
    AreaEntered += OnAreaEntered;
    AreaExited += OnAreaExited;
  }

  ~Button()
  {
    AreaEntered -= OnAreaEntered;
    AreaExited -= OnAreaExited;
  }

  private void OnAreaEntered(Area2D area)
  {
    if (area is not ButtonPresser) return;

    EmitSignal(SignalName.ButtonPressedChanged, true);
    UnpressedSprite.SetDeferred(CanvasItem.PropertyName.Visible, false);
    DepressedSprite.SetDeferred(CanvasItem.PropertyName.Visible, true);
  }

  private void OnAreaExited(Area2D area)
  {
    if (area is not ButtonPresser) return;

    EmitSignal(SignalName.ButtonPressedChanged, false);
    UnpressedSprite.SetDeferred(CanvasItem.PropertyName.Visible, true);
    DepressedSprite.SetDeferred(CanvasItem.PropertyName.Visible, false);
  }
}
