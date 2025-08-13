using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour {
    [Header("Map Settings")]
    public int width, height;

    [Header("References")]
    [SerializeField] private Transform _cam;
    [SerializeField] private Tile _tilePrefab;
    [SerializeField] private Turtle _turtlePrefab;
    [SerializeField] private Box _boxPrefab;
    [SerializeField] private PowerUp _powerUpPrefab;

    [SerializeField] private Sprite[] sand_sprites;
    [SerializeField] private Sprite[] rock_sprites;
    [SerializeField] private Sprite[] destination_sprites;
    [SerializeField] private Sprite[] teleport_in_sprites;
    [SerializeField] private Sprite[] teleport_out_sprites;
    [SerializeField] private Sprite[] oil_sprites;

    [SerializeField] private Sprite turtle1_sprites;
    [SerializeField] private Sprite turtle2_sprites;
    [SerializeField] private Sprite turtle1_super_sprites;
    [SerializeField] private Sprite turtle2_super_sprites;

    [SerializeField] private Sprite[] turtle1_box1_sprites;
    [SerializeField] private Sprite[] turtle1_box2_sprites;
    [SerializeField] private Sprite[] turtle1_box3_sprites;
    [SerializeField] private Sprite[] turtle2_box1_sprites;
    [SerializeField] private Sprite[] turtle2_box2_sprites;
    [SerializeField] private Sprite[] turtle2_box3_sprites;
    [SerializeField] private Sprite[] bothturtle_box1_sprites;
    [SerializeField] private Sprite[] bothturtle_box2_sprites;
    [SerializeField] private Sprite[] bothturtle_box3_sprites;

    [SerializeField] private Sprite[] power_up_sprites;

    [SerializeField] private Sprite turtle_wingate_lock;
    [SerializeField] private Sprite turtle_wingate_unlock;

    [SerializeField] private MapGenerator mapGenerator; // assign via Inspector
    [SerializeField] private BackgroundGenerator backgroundGenerator; // assign via Inspector
    public GameObject winPopup; // assign via Inspector
    

    // Reference to the LevelDirectManager
    private LevelDirectManager levelSelectionManager;

    // Dictionary to store the tiles with their positions as keys
    public Dictionary<Vector2, Tile> tilesDictionary;
    public Dictionary<int, Vector2[]> teleportDictionary;
    public Vector2 turtles1Position;
    public Vector2 turtles2Position;
    public Dictionary<Vector2, Box> boxesDictionary;
    public Dictionary<Vector2, PowerUp> powerUpsDictionary;
    public Dictionary<Vector2, Tile> winGateDictionary;


    void Awake() {
        tilesDictionary = new Dictionary<Vector2, Tile>();
        teleportDictionary = new Dictionary<int, Vector2[]>();
        turtles1Position = new Vector2(0, 0);
        turtles2Position = new Vector2(0, 0);
        boxesDictionary = new Dictionary<Vector2, Box>();
        powerUpsDictionary = new Dictionary<Vector2, PowerUp>();
        winGateDictionary = new Dictionary<Vector2, Tile>();
    }

    void Start() {
        string filePath = LevelDirectManager.levelPath;
        string backgroundPath = LevelDirectManager.backgroundPath;
        // Debug.Log("Level path: " + filePath);
        // Pass this MapManager instance to the MapGenerator

        mapGenerator.GenerateMap(filePath, this);
        backgroundGenerator.LoadImage(backgroundPath);
    }

    public Tile GetTileAtPosition(Vector2 pos) {
        tilesDictionary.TryGetValue(pos, out var tile);
        return tile;
    }
    public void AddTileToDictionary(Vector2 pos, Tile tile) {
        if (!tilesDictionary.ContainsKey(pos)) {
            tilesDictionary.Add(pos, tile);
        }
    }
    public void RemoveTileFromDictionary(Vector2 pos) {
        if (tilesDictionary.ContainsKey(pos)) {
            tilesDictionary.Remove(pos);
        }
    }

    public void AddTeleportToDictionary(int tile_index, int in_out, Vector2 teleport) {
        if (!teleportDictionary.ContainsKey(tile_index)) {
            teleportDictionary.Add(tile_index, new Vector2[2]);
        }

        teleportDictionary[tile_index][in_out] = teleport;
    }
    public Vector2[] GetTeleportAtIndex(int index) {
        teleportDictionary.TryGetValue(index, out var teleport);
        return teleport;
    }


    public Box GetBoxAtPosition(Vector2 pos) {
        boxesDictionary.TryGetValue(pos, out var box);
        return box;
    }
    public void AddBoxToDictionary(Vector2 pos, Box box) {
        if (!boxesDictionary.ContainsKey(pos)) {
            boxesDictionary.Add(pos, box);
        }
    }
    public void RemoveBoxFromDictionary(Vector2 pos) {
        if (boxesDictionary.ContainsKey(pos)) {
            boxesDictionary.Remove(pos);
        }
    }
    public void printAllBoxes() {
        foreach (var box in boxesDictionary) {
            Debug.Log("Box at position: " + box.Key + " with type: " + box.Value.boxType);
        }
    }


    public PowerUp GetPowerUpAtPosition(Vector2 pos) {
        powerUpsDictionary.TryGetValue(pos, out var powerUp);
        return powerUp;
    }
    public void AddPowerUpToDictionary(Vector2 pos, PowerUp powerUp) {
        if (!powerUpsDictionary.ContainsKey(pos)) {
            powerUpsDictionary.Add(pos, powerUp);
        }
    }
    public void RemovePowerUpFromDictionary(Vector2 pos) {
        if (powerUpsDictionary.ContainsKey(pos)) {
            powerUpsDictionary.Remove(pos);
        }
    }

    public Tile GetWinGateAtPosition(Vector2 pos) {
        winGateDictionary.TryGetValue(pos, out var winGate);
        return winGate;
    }
    public void AddWinGateToDictionary(Vector2 pos, Tile winGate) {
        if (!winGateDictionary.ContainsKey(pos)) {
            winGateDictionary.Add(pos, winGate);
        }
    }



    public void updateTurtle1Position(Vector2 pos) {
        turtles1Position = pos;
    }
    public void updateTurtle2Position(Vector2 pos) {
        turtles2Position = pos;
    }

    // These properties allow MapGenerator to access needed prefabs and sprites
    public Tile TilePrefab => _tilePrefab;
    public Turtle TurtlePrefab => _turtlePrefab;
    public Box BoxPrefab => _boxPrefab;
    public PowerUp PowerUpPrefab => _powerUpPrefab;

    public Sprite[] SandSprites => sand_sprites;
    public Sprite[] RockSprites => rock_sprites;
    public Sprite[] DestinationSprites => destination_sprites;
    public Sprite[] TeleportInSprites => teleport_in_sprites;
    public Sprite[] TeleportOutSprites => teleport_out_sprites;
    public Sprite[] OilSprites => oil_sprites;

    public Sprite Turtle1Sprites => turtle1_sprites;
    public Sprite Turtle2Sprites => turtle2_sprites;
    public Sprite Turtle1SuperSprites => turtle1_super_sprites;
    public Sprite Turtle2SuperSprites => turtle2_super_sprites;
    public Sprite[] Turtle1Box1Sprites => turtle1_box1_sprites;
    public Sprite[] Turtle1Box2Sprites => turtle1_box2_sprites;
    public Sprite[] Turtle1Box3Sprites => turtle1_box3_sprites;
    public Sprite[] Turtle2Box1Sprites => turtle2_box1_sprites;
    public Sprite[] Turtle2Box2Sprites => turtle2_box2_sprites;
    public Sprite[] Turtle2Box3Sprites => turtle2_box3_sprites;
    public Sprite[] BothTurtleBox1Sprites => bothturtle_box1_sprites;
    public Sprite[] BothTurtleBox2Sprites => bothturtle_box2_sprites;
    public Sprite[] BothTurtleBox3Sprites => bothturtle_box3_sprites;
    public Sprite[] PowerUpSprites => power_up_sprites;

    public Sprite TurtleWingateLock => turtle_wingate_lock;
    public Sprite TurtleWingateUnlock => turtle_wingate_unlock;

    public GameObject WinPopup => winPopup;

    public Transform CameraTransform => _cam.transform;
}