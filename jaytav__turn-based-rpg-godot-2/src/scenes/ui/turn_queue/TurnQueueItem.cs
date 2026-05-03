using Godot;
using Godot.Collections;

public partial class TurnQueueItem : Control
{
    public Character Character;

    private TextureRect _focusedOutline;
    private TextureRect _outline;
    private TextureRect _turnEndedTint;

    private Color _outlineColor = Colors.White;
    private Color _outlineFocusedColor = Colors.White;

    public override void _Ready()
    {
        GetNode<TurnController>("/root/Main/Controllers/TurnController").CharacterTurnsStarted += onCharacterTurnsStarted;

        Character.TurnEnded += onCharacterTurnEnded;
        Character.Focused += onCharacterFocused;
        Character.Unfocused += onCharacterUnfocused;
        Character.TreeExited += onCharacterTreeExited;

        _outlineColor = Character.Team.Color;
        _focusedOutline = GetNode<TextureRect>("FocusedOutline");
        _outline = GetNode<TextureRect>("Outline");
        _outline.Modulate = _outlineColor;
        _turnEndedTint = GetNode<TextureRect>("TurnEndedTint");
    }

    private void expand()
    {
        CustomMinimumSize = new Vector2(96, 96);
    }

    private void collapse()
    {
        CustomMinimumSize = new Vector2(64, 64);
    }

    private void onButtonPressed()
    {
        Character.Focus();
    }

    private void onCharacterTurnsStarted(Array<Character> characters)
    {
        _turnEndedTint.Visible = false;
        _outline.Modulate = _outlineColor;

        if (characters.Contains(Character))
        {
            expand();
        }
        else
        {
            collapse();
        }
    }

    private void onCharacterTurnEnded(Character character)
    {
        _turnEndedTint.Visible = true;
        _focusedOutline.Visible = false;
    }

    private void onCharacterFocused(Character character)
    {
        _focusedOutline.Visible = true;
    }

    private void onCharacterUnfocused(Character character)
    {
        _focusedOutline.Visible = false;
    }

    private void onCharacterTreeExited()
    {
        QueueFree();
    }
}
