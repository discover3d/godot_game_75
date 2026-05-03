using Godot;
using Godot.Collections;

// Handles character actions
public partial class CharacterController : Controller
{
    private Array<Character> _characters = new();
    private Array<Character> _activeCharacters = new();

    private string actionIndex = "Move";
    private MouseController _mouseController;

    public override void Run()
    {
        GD.Print("CharacterController: Run()");
        Node characters = GetNode("/root/Main/World/Characters");
        characters.ChildEnteredTree += onChildEnteredTree;
        characters.ChildExitingTree += onChildExitingTree;

        foreach (Character character in characters.GetChildren())
        {
            _characters.Add(character);
            character.TurnStarted += onCharacterTurnStarted;
            character.Focused += onCharacterFocused;
        }

        _mouseController = GetNode<MouseController>("/root/Main/Controllers/MouseController");
    }

    public override void _Process(double delta)
    {
        if (_activeCharacters.Count == 0)
        {
            return;
        }

        refreshActionPath();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_activeCharacters.Count == 0)
        {
            return;
        }

        Character character = _activeCharacters[0];

        if (@event.IsActionPressed("CharacterActionPrimary"))
        {
            GD.Print($"CharacterController: _UnhandledInput(): CharacterActionPrimary: {character.Name}");

            if (!character.Actions.ContainsKey(actionIndex))
            {
                GD.Print($"Character Action does not exist: {actionIndex}");
                return;
            }

            ActionContext actionContext = getActionContext();
            character.Actions[actionIndex].TryDoAction(actionContext);
        }
        else if (@event.IsActionPressed("CharacterEndTurn"))
        {
            GD.Print($"CharacterController: _UnhandledInput(): CharacterEndTurn: {character.Name}");

            _activeCharacters.Remove(character);
            tryFocusFirstCharacter();
            character.EndTurn();
        }
        else if (@event.IsActionPressed("CharacterNext"))
        {
            nextActiveCharacter();
            tryFocusFirstCharacter();
        }
    }

    private void nextActiveCharacter()
    {
        Character character = _activeCharacters[0];
        _activeCharacters.Remove(character);
        _activeCharacters.Add(character);
    }

    private void tryFocusFirstCharacter()
    {
        if (_activeCharacters.Count == 0)
        {
            return;
        }

        _activeCharacters[0].Focus();
    }

    private void refreshActionPath()
    {
        Vector3 mousePosition = _mouseController.GetMousePositionInWorld();

        // mouse position not within world boundary
        if (mousePosition == Vector3.Zero)
        {
            return;
        }

        NavigationAgent3D navigationAgent = _activeCharacters[0].GetNode<NavigationAgent3D>("NavigationAgent3D");

        // mouse position of action path is the same
        if (mousePosition == navigationAgent.TargetPosition)
        {
            return;
        }

        navigationAgent.TargetPosition = _mouseController.GetMousePositionInWorld();
        navigationAgent.GetNextPathPosition();
    }

    private ActionContext getActionContext()
    {
        ActionContext context = new ActionContext();
        context.Character = _activeCharacters[0];

        NavigationAgent3D navigationAgent = context.Character.GetNode<NavigationAgent3D>("NavigationAgent3D");
        context.Positions.AddRange(navigationAgent.GetCurrentNavigationPath());

        return context;
    }

    private void onChildEnteredTree(Node node)
    {
        Character character = (Character)node;
        character.TurnStarted += onCharacterTurnStarted;
        _characters.Add(character);
    }

    private void onChildExitingTree(Node node)
    {
        Character character = (Character)node;
        _characters.Add(character);

        if (_activeCharacters.Contains(character))
        {
            _activeCharacters.Remove(character);
        }
    }

    private void onCharacterTurnStarted(Character character)
    {
        _activeCharacters.Add(character);
    }

    private void onCharacterFocused(Character character)
    {
        foreach (Character unfocusCharacter in _characters)
        {
            if (unfocusCharacter == character)
            {
                // if focused character is an active character, move character to front
                if (_activeCharacters.Contains(character))
                {
                    while (_activeCharacters[0] != character)
                    {
                        nextActiveCharacter();
                    }

                    GD.Print($"CharacterController: onCharacterFocused(): Active Character: {character.Name}");

                    // enable navigation debug
                    unfocusCharacter.GetNode<NavigationAgent3D>("NavigationAgent3D").DebugEnabled = true;
                }

                continue;
            }

            // disable navigation debug
            unfocusCharacter.GetNode<NavigationAgent3D>("NavigationAgent3D").DebugEnabled = false;
            unfocusCharacter.Unfocus();
        }
    }
}
