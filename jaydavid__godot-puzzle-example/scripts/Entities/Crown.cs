using Godot;

public partial class Crown : Area2D
{
  [Signal]
  public delegate void CrownCollectedEventHandler();

  [Export]
  public PackedScene NextScene { get; private set; }

  public override void _Ready()
  {
    BodyEntered += OnBodyEntered;
  }

  ~Crown()
  {
    BodyEntered -= OnBodyEntered;
  }

  private void OnBodyEntered(Node2D body)
  {
    if (body is not Player) return;

    EmitSignal(SignalName.CrownCollected);
    SceneManager.Instance.LoadScene(NextScene.ResourcePath);
  }
}
