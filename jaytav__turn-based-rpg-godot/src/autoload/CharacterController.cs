using Godot;
using System;

public partial class CharacterController : Node
{
    private Character _activeCharacter;
    private Action _activeAction;

    public override void _Ready()
    {
        GetNode<GameDataController>("/root/GameDataController").GameLoaded += onGameDataControllerGameLoaded;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_activeCharacter == null || _activeAction == null)
        {
            return;
        }

        if (@event.IsActionPressed("PrimaryAction"))
        {
            ActionContext context = getActionContext();
            _activeAction.Do(context);
        }
    }

    private ActionContext getActionContext()
    {
        ActionContext context = new ActionContext();
        context.Character = _activeCharacter;

        TileMap tileMap = GetNode<TileMap>("/root/Main/World/TileMap");
        context.GridPosition = tileMap.LocalToMap(_activeCharacter.GetGlobalMousePosition());
        context.WorldPosition = tileMap.MapToLocal((Vector2I)context.GridPosition);

        return context;
    }

    public void onActionBarButtonPressed(string actionName)
    {
        _activeAction = _activeCharacter.GetNode<Action>($"Actions/{actionName}");
        GD.Print($"CharacterController: active action updated to {_activeAction.Name}");
    }

    private void onGameDataControllerGameLoaded()
    {
        _activeCharacter = GetNode<Character>("/root/Main/World/Character");
        _activeAction = _activeCharacter.GetNode("Actions").GetChild<Action>(0);
    }
}
