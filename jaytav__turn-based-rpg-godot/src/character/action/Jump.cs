using Godot;
using System;

public partial class Jump : Action
{
    public override void Do(ActionContext context)
    {
        context.Character.Position = context.WorldPosition;
    }
}
