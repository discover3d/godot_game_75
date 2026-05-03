using Godot;
using System;

public abstract partial class Action : Node
{
    public abstract void Do(ActionContext context);
}
