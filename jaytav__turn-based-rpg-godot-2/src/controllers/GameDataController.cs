using Godot;

public partial class GameDataController : Controller
{
    [Export]
    private GameData _gameData;

    private PackedScene _character = GD.Load<PackedScene>("res://src/character/Character.tscn");

    public override void Run()
    {
        GD.Print("GameDataController: Run()");

        if (_gameData == null)
        {
            GD.Print("GameDataController: No game data to load");
            return;
        }

        loadCharacters();
    }

    private void loadCharacters()
    {
        Node characters = GetNode("/root/Main/World/Characters");

        foreach (CharacterData characterData in _gameData.Characters)
        {
            Character character = _character.Instantiate<Character>();
            character.Name = characterData.ResourceName;
            character.Position = characterData.Position;
            character.Actions = characterData.Actions;
            character.Stats = characterData.Stats;
            character.Team = characterData.Team;

            Material material = character.GetNode<MeshInstance3D>("MeshInstance3D").Mesh.SurfaceGetMaterial(0);
            ((StandardMaterial3D)material).AlbedoColor = characterData.Team.Color;

            characters.AddChild(character);
        }
    }
}
