using Godot;
using System;

public partial class ActionBarButton : Control
{
    [Signal]
    public delegate void PressedEventHandler(string action);

    private void onButtonPressed()
    {
        EmitSignal(nameof(Pressed), GetNode<Button>("Button").Text);
    }
}
