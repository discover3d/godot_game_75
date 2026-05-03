using Godot;
using System;

public partial class GameDataController : Node
{
    [Signal]
    public delegate void GameLoadedEventHandler();

    private Character _activeCharacter;
    private GameData _activeGameData;

    public async void LoadGame(GameData gameData)
    {
        GD.Print($"GameDataController: loading game ({gameData.ResourceName})");

        _activeGameData = gameData;
        Node existingWorld = GetTree().GetFirstNodeInGroup("World");

        if (existingWorld != null)
        {
            existingWorld.QueueFree();
            await ToSignal(existingWorld, "tree_exited");
        }

        PackedScene world = GD.Load<PackedScene>($"res://src/scenes/world/worlds/{gameData.World}.tscn");
        Node2D worldInstance = world.Instantiate<Node2D>();

        // load character
        _activeCharacter = loadCharacter(gameData.CharacterData);

        // add character to world
        worldInstance.AddChild(_activeCharacter);
        GetNode("/root/Main").AddChild(worldInstance);

        // add in game screen to ui
        GetNode<UIController>("/root/UIController").SetScreen("InGame");
        EmitSignal(nameof(GameLoaded));
    }

    public void SaveGame()
    {
        GD.Print($"GameDataController: saving game ({_activeGameData.ResourceName})");

        _activeGameData.CharacterData.Position = _activeCharacter.Position;
        ResourceSaver.Save(_activeGameData, _activeGameData.ResourcePath);
    }

    public void DeleteGame(GameData gameData)
    {
        GD.Print($"GameDataController: deleting game ({gameData.ResourceName})");

        DirAccess.RemoveAbsolute(gameData.ResourcePath);
    }

    private Character loadCharacter(CharacterData characterData)
    {
        PackedScene character = GD.Load<PackedScene>("res://src/character/Character.tscn");
        Character characterInstance = character.Instantiate<Character>();
        characterInstance.GetNode<Sprite2D>("Sprite2D").Modulate = characterData.Color;
        characterInstance.GetNode<Sprite2D>("Sprite2D").Texture = characterData.Texture;
        characterInstance.Position = characterData.Position;

        foreach (string actionName in characterData.Actions)
        {
            CSharpScript actionScript = GD.Load<CSharpScript>($"res://src/character/action/{actionName}.cs");
            Action actionNode = (Action)actionScript.New();
            actionNode.Name = actionName;
            characterInstance.GetNode("Actions").AddChild(actionNode);
        }

        return characterInstance;
    }
}
