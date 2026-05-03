using Godot;

public partial class Door : StaticBody2D
{
  [Export]
  public Button OpenButton { get; private set; }

  [Export]
  public Sprite2D OpenSprite { get; private set; }

  [Export]
  public Sprite2D ClosedSprite { get; private set; }

  [Export]
  public CollisionShape2D Collision { get; private set; }

  public override void _Ready()
  {
    OpenButton.ButtonPressedChanged += OnButtonPressChanged;
  }

  ~Door()
  {
    OpenButton.ButtonPressedChanged += OnButtonPressChanged;
  }

  private void OnButtonPressChanged(bool pressed)
  {
    OpenSprite.SetDeferred(CanvasItem.PropertyName.Visible, pressed);
    ClosedSprite.SetDeferred(CanvasItem.PropertyName.Visible, !pressed);
    Collision.SetDeferred(CollisionShape2D.PropertyName.Disabled, pressed);
  }
}