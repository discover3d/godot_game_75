using Godot;
using Godot.Collections;

public partial class ActionContext : Resource
{
    public Character Character;
    public Array<Vector3> Positions = new();
}
