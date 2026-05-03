using Godot;
using Godot.Collections;

// Handles character turns, used to start turns
public partial class TurnController : Controller
{
    [Signal]
    public delegate void CharacterTurnsStartedEventHandler(Array<Character> characters);

    [Signal]
    public delegate void CharactersInitializedEventHandler(Array<Character> characters);

    private Array<Character> _characters = new();
    private Array<Character> _activeCharacters = new();
    private Array<Character> _activeCharactersEnded = new();

    public override void Run()
    {
        GD.Print("TurnController: Run()");
        Node characters = GetNode("/root/Main/World/Characters");
        characters.ChildEnteredTree += onChildEnteredTree;
        characters.ChildExitingTree += onChildExitingTree;

        foreach (Character character in characters.GetChildren())
        {
            _characters.Add(character);
        }

        EmitSignal(nameof(CharactersInitialized), _characters);
        startNextTurn();
    }

    private void startNextTurn()
    {
        foreach (Character character in _activeCharacters)
        {
            character.TurnEnded -= onActiveCharacterTurnEnded;
        }

        // get next character and start turn
        int nextCharacterIndex = 0;

        if (_activeCharacters.Count > 0)
        {
            Character activeCharacterLast = _activeCharacters[_activeCharacters.Count - 1];
            nextCharacterIndex = _characters.IndexOf(activeCharacterLast) + 1;
            nextCharacterIndex = _characters.Count == nextCharacterIndex ? 0 : nextCharacterIndex;
        }

        _activeCharacters.Clear();
        _activeCharactersEnded.Clear();

        Character nextCharacter = _characters[nextCharacterIndex];

        _activeCharacters.Add(nextCharacter);
        nextCharacter.TurnEnded += onActiveCharacterTurnEnded;
        nextCharacter.StartTurn();

        // loop to group with next character's turn
        for (int i = nextCharacterIndex + 1; i < _characters.Count; i++) {
            Character character = _characters[i];

            // stop starting next turn on character team change or if end of queue reached
            if (nextCharacter.Team.GetInstanceId() != character.Team.GetInstanceId() || _characters[0] == character)
            {
                break;
            }

            _activeCharacters.Add(character);
            character.TurnEnded += onActiveCharacterTurnEnded;
            character.StartTurn();
        }

        GD.Print("TurnController: startNextTurn(): Turns started:");
        foreach (Character character in _activeCharacters)
        {
            GD.Print($"    {character.Name}");
        }

        nextCharacter.Focus();
        EmitSignal("CharacterTurnsStarted", _activeCharacters);
    }

    private void onChildEnteredTree(Node node)
    {
        _characters.Add((Character)node);
    }

    private void onChildExitingTree(Node node)
    {
        Character character = (Character)node;
        _characters.Remove(character);

        if (_activeCharacters.Contains(character))
        {
            _activeCharacters.Remove(character);
        }
    }

    private void onActiveCharacterTurnEnded(Character character)
    {
        _activeCharactersEnded.Add(character);
        character.TurnEnded -= onActiveCharacterTurnEnded;

        if (_activeCharacters.Count == _activeCharactersEnded.Count)
        {
            startNextTurn();
        }
    }
}
