using Godot;
using System;

public partial class Move : Action
{
    public override void Do(ActionContext context)
    {
        context.Character.Position = context.WorldPosition;
    }
}
