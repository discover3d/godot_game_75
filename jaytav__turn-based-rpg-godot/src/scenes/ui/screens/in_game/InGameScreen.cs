using Godot;

public partial class InGameScreen : Screen
{
    private Control _gameMenu;
    private PackedScene _actionBarButton = GD.Load<PackedScene>("res://src/scenes/ui/screens/in_game/ActionBarButton.tscn");

    public override void _Ready()
    {
        base._Ready();
        GetNode<GameDataController>("/root/GameDataController").GameLoaded += onGameDataControllerGameLoaded;
        _gameMenu = GetNode<Control>("GameMenu");
        _gameMenu.Visible = false;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("Exit"))
        {
            _gameMenu.Visible = !_gameMenu.Visible;
        }
    }

    private void setupActionBarButtons()
    {
        Node container = GetNode("ActionBar");
        CharacterController characterController = GetNode<CharacterController>("/root/CharacterController");

        foreach (Action action in GetNode("/root/Main/World/Character/Actions").GetChildren())
        {
            ActionBarButton actionBarButtonInstance = _actionBarButton.Instantiate<ActionBarButton>();
            actionBarButtonInstance.GetNode<Button>("Button").Text = action.Name;
            actionBarButtonInstance.Pressed += characterController.onActionBarButtonPressed;
            container.AddChild(actionBarButtonInstance);
        }
    }

    private void onGameDataControllerGameLoaded()
    {
        setupActionBarButtons();
    }

    private void onContinueButtonPressed()
    {
        _gameMenu.Visible = false;
    }

    private void onSaveButtonPressed()
    {
        GetNode<GameDataController>("/root/GameDataController").SaveGame();
    }

    private void onExitButtonPressed()
    {
        GetTree().GetFirstNodeInGroup("World").QueueFree();
        UIController.SetScreen("MainMenu");
    }

    private void onLoadGameButtonPressed()
    {
        UIController.SetScreen("LoadGame");
    }
}
