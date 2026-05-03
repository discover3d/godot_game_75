using Godot;
using Godot.Collections;

public partial class CharacterData : Resource
{
    [Export]
    public Vector3 Position;

    [Export]
    public Dictionary<string, Action> Actions = new();

    [Export]
    public Dictionary<string, Stat> Stats = new();

    [Export]
    public CharacterTeamData Team = new();
}
