using Godot;

public partial class Connection : Node2D
{
  [Export]
  public Button OpenButton { get; private set; }

  [Export]
  public Sprite2D InactiveSprite { get; private set; }

  [Export]
  public Sprite2D ActiveSprite { get; private set; }

  public override void _Ready()
  {
    OpenButton.ButtonPressedChanged += OnButtonPressChanged;
  }

  ~Connection()
  {
    OpenButton.ButtonPressedChanged += OnButtonPressChanged;
  }

  private void OnButtonPressChanged(bool pressed)
  {
    ActiveSprite.SetDeferred(CanvasItem.PropertyName.Visible, pressed);
    InactiveSprite.SetDeferred(CanvasItem.PropertyName.Visible, !pressed);
  }
}
