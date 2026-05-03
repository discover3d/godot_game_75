using Godot;

public partial class SceneManager : Node
{
  public static SceneManager Instance { get; private set; }

  public Node CurrentScene { get; private set; }

  public override void _Ready()
  {
    Instance = this;
    var root = GetTree().Root;
    CurrentScene = root.GetChild(root.GetChildCount() - 1);
  }

  public override void _Input(InputEvent @event)
  {
    if (@event.IsActionPressed(Constants.Input.Reset))
      LoadScene(CurrentScene.SceneFilePath);
  }

  public void LoadScene(string path)
  {
    CallDeferred(MethodName.DeferredLoadScene, path);
  }

  private void DeferredLoadScene(string path)
  {
    CurrentScene.Free();
    var nextScene = GD.Load<PackedScene>(path);
    CurrentScene = nextScene.Instantiate();
    GetTree().Root.AddChild(CurrentScene);
    GetTree().CurrentScene = CurrentScene;
  }
}