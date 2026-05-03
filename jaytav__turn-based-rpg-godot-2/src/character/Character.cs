using Godot;
using Godot.Collections;

public partial class Character : Node3D
{
    [Signal]
    public delegate void TurnStartedEventHandler(Character character);

    [Signal]
    public delegate void TurnEndedEventHandler(Character character);

    [Signal]
    public delegate void FocusedEventHandler(Character character);

    [Signal]
    public delegate void UnfocusedEventHandler(Character character);

    public Dictionary<string, Action> Actions = new();
    public Dictionary<string, Stat> Stats = new();
    public CharacterTeamData Team;

    public void StartTurn()
    {
        EmitSignal(nameof(TurnStarted), this);
    }

    public void EndTurn()
    {
        EmitSignal(nameof(TurnEnded), this);
    }

    public void Focus()
    {
        EmitSignal(nameof(Focused), this);
    }

    public void Unfocus()
    {
        EmitSignal(nameof(Unfocused), this);
    }
}
