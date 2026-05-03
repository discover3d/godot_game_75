using Godot;
using Godot.Collections;

public partial class TurnQueue : Control
{
    private PackedScene _turnQueueItem = GD.Load<PackedScene>("res://src/scenes/ui/turn_queue/TurnQueueItem.tscn");

    public override void _Ready()
    {
        TurnController turnController = GetNode<TurnController>("/root/Main/Controllers/TurnController");
        turnController.CharactersInitialized += onTurnControllerCharactersInitialized;
    }

    private void onTurnControllerCharactersInitialized(Array<Character> characters)
    {
        HFlowContainer container = GetNode<HFlowContainer>("Container");

        foreach (Character character in characters)
        {
            TurnQueueItem turnQueueItem = _turnQueueItem.Instantiate<TurnQueueItem>();
            turnQueueItem.Character = character;
            container.AddChild(turnQueueItem);
        }
    }
}
