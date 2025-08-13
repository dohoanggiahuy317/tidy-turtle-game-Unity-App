using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class MapGenerator : MonoBehaviour {

    void Start() {
        // Replace these with your actual filePath and MapManager instance.
        string filePath =  LevelDirectManager.levelPath;;
        MapManager mapManager = FindObjectOfType<MapManager>();
        
        if (mapManager == null) {
            Debug.LogError("MapManager not found in the scene.");
            return;
        }
        
        Debug.Log("Starting GenerateMap coroutine...");
        StartCoroutine(GenerateMap(filePath, mapManager));
    }

    // Generate the map using the file at filePath and update the provided MapManager
    public IEnumerator GenerateMap(string filePath, MapManager mapManager) {
        
        string fileContents = "";
                
        // Check if the filePath is a URL by detecting "://"
        if (filePath.Contains("://") || filePath.Contains(":///")) {
            UnityWebRequest www = UnityWebRequest.Get(filePath);
            yield return www.SendWebRequest();

            Debug.Log(www);
            
            if (www.result != UnityWebRequest.Result.Success) {
                Debug.LogError("Error loading file: " + www.error);
                yield break;
            }
            fileContents = www.downloadHandler.text;
        }
        else {
            // For local file paths in standalone builds
            if (System.IO.File.Exists(filePath)) {
                fileContents = System.IO.File.ReadAllText(filePath);
                // Debug.Log(fileContents);
            }
            else {
                Debug.LogError("File not found: " + filePath);
                yield break;
            }
        }


        string[] lines = fileContents.Split(new[] { "\r\n", "\r", "\n" }, System.StringSplitOptions.RemoveEmptyEntries);

        // Set dimensions in MapManager
        mapManager.height = lines.Length;
        mapManager.width = 0;

        // Create tiles based on file content
        for (int ny = 0; ny < mapManager.height; ny++) {
            string[] elements = lines[ny].Split(new[] { "," }, System.StringSplitOptions.RemoveEmptyEntries);
            mapManager.width = Mathf.Max(mapManager.width, elements.Length);
            for (int x = 0; x < elements.Length; x++) {
                int y = -ny;
                Vector3 spawnPos = new Vector3(x, y, 0);
                string val = elements[x];

                // 0 to 50 = SAND
                if (0 <= int.Parse(val) && int.Parse(val) <= 50) {
                    int intval = int.Parse(val);
                    SpawnSandTile(x, y, spawnPos, mapManager, intval);
                }
                // 51 = ROCK
                else if (51 <= int.Parse(val) && int.Parse(val) <= 60) {
                    SpawnRockTile(x, y, spawnPos, mapManager);
                }
                // 61 = DESTINATION
                else if (val == "61" || val == "62" || val == "63") {
                    SpawnDestinationTile(x, y, spawnPos, mapManager, int.Parse(val) - 60);
                }
                // 70 to 79 = TELEPORT IN
                else if (70 <= int.Parse(val) && int.Parse(val) <= 79) {
                    SpawnTeleportInTile(x, y, spawnPos, mapManager, int.Parse(val) - 70);
                }
                // 80 to 89 = TELEPORT OUT
                else if (80 <= int.Parse(val) && int.Parse(val) <= 89) {
                    SpawnTeleportOutTile(x, y, spawnPos, mapManager, int.Parse(val) - 80);
                }


                // 95 -> 98 = OIL
                else if (val == "95" || val == "96" || val == "97" || val == "98") {
                    SpawnOilTile(x, y, spawnPos, mapManager, int.Parse(val) - 94);
                }

                // 500 = TURTLE1
                if (val == "500") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnTurtle(x, y, spawnPos, mapManager, 1);
                }
                // 501 = TURTLE2
                if (val == "501") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnTurtle(x, y, spawnPos, mapManager, 2);
                }


                // 101 = BOX1
                if (val == "101") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnBox(x, y, spawnPos, mapManager, 1, 1);
                }
                if (val == "102") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnBox(x, y, spawnPos, mapManager, 1, 2);
                }
                if (val == "103") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnBox(x, y, spawnPos, mapManager, 1, 3);
                }
                if (val == "201") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnBox(x, y, spawnPos, mapManager, 2, 1);
                }
                if (val == "202") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnBox(x, y, spawnPos, mapManager, 2, 2);
                }
                if (val == "203") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnBox(x, y, spawnPos, mapManager, 2, 3);
                }
                if (val == "301") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnBox(x, y, spawnPos, mapManager, 3, 1);
                }
                if (val == "302") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnBox(x, y, spawnPos, mapManager, 3, 2);
                }
                if (val == "303") {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnBox(x, y, spawnPos, mapManager, 3, 3);
                }

                // 600 to 609 = PowerUp
                if (600 <= int.Parse(val) && int.Parse(val) <= 609) {
                    SpawnSandTile(x, y, spawnPos, mapManager);
                    SpawnPowerUp(x, y, spawnPos, mapManager, int.Parse(val) - 600);
                }

                if (val == "700") {
                    SpawnWinGate(x, y, spawnPos, mapManager);
                }

                if (val == "901") {
                    SpawnTutorialTile(x, y, spawnPos, mapManager, ConstantController.TutorialType1);                
                }
                if (val == "902") {
                    SpawnTutorialTile(x, y, spawnPos, mapManager, ConstantController.TutorialType2);                
                }
                if (val == "903") {
                    SpawnTutorialTile(x, y, spawnPos, mapManager, ConstantController.TutorialType3);                
                }
                if (val == "904") {
                    SpawnTutorialTile(x, y, spawnPos, mapManager, ConstantController.TutorialType4);                
                }
            }

        }

        // Center the camera and adjust orthographic size based on map dimensions and aspect ratio
        Camera cam = mapManager.CameraTransform.GetComponent<Camera>();
        Vector3 centerPos = new Vector3(
            mapManager.width / 2f - 0.5f,
            - (mapManager.height / 2f - 0.5f),
            -1);
        mapManager.CameraTransform.position = centerPos;
        if (cam != null) {
            float offset = 1f;
            float aspect = cam.aspect;
            float verticalSize = mapManager.height / 2f + offset;
            float horizontalSize = mapManager.width / (2f * aspect) + offset;
            cam.orthographicSize = Mathf.Max(verticalSize, horizontalSize);
        }
    }



    // -------------------------------------------
    // Helper method to spawn a sand tile and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnSandTile(int x, int y, Vector3 spawnPos, MapManager mapManager, int intvalfrom0 = 0) {
        Tile spawnedTile = Instantiate(mapManager.TilePrefab, spawnPos, Quaternion.identity);
        spawnedTile.name = $"Tile ({x} {y})";
        spawnedTile.tileType = ConstantController.SandType; // Set tile type

        // Set the tile sprite
        spawnedTile.Init(mapManager.SandSprites[intvalfrom0]);

        mapManager.AddTileToDictionary(new Vector2(x, y), spawnedTile);
    }


    // -------------------------------------------
    // Helper method to spawn a rock tile and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnRockTile(int x, int y, Vector3 spawnPos, MapManager mapManager) {
        Tile spawnedTile = Instantiate(mapManager.TilePrefab, spawnPos, Quaternion.identity);
        spawnedTile.name = $"Tile ({x} {y})";
        spawnedTile.tileType = ConstantController.RockType; // Set tile type

        // Alternate sprite based on position
        spawnedTile.Init(mapManager.RockSprites[0]);
        mapManager.AddTileToDictionary(new Vector2(x, y), spawnedTile);
    }

    // -------------------------------------------
    // Helper method to spawn a destination tile and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnDestinationTile(int x, int y, Vector3 spawnPos, MapManager mapManager, int intvalfrom1) {
        Tile spawnedTile = Instantiate(mapManager.TilePrefab, spawnPos, Quaternion.identity);
        spawnedTile.name = $"Tile ({x} {y})";
        spawnedTile.tileType = ConstantController.DestinationType; // Set tile type
        spawnedTile.trashType = intvalfrom1; // Set trash type

        // Alternate sprite based on position
        spawnedTile.Init(mapManager.DestinationSprites[intvalfrom1 - 1]);
        mapManager.AddTileToDictionary(new Vector2(x, y), spawnedTile);
    }

    // -------------------------------------------
    // Helper method to spawn a teleport in tile and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnTeleportInTile(int x, int y, Vector3 spawnPos, MapManager mapManager, int intvalfrom1) {
        Tile spawnedTile = Instantiate(mapManager.TilePrefab, spawnPos, Quaternion.identity);
        spawnedTile.name = $"Tile ({x} {y})";
        spawnedTile.tileType = ConstantController.TeleportInType; // Set tile type
        spawnedTile.teleport_index = intvalfrom1; // Set teleport in index
        spawnedTile.teleport_in_coor = new Vector2(x, y); // Set teleport in coordinate

        // Alternate sprite based on position
        spawnedTile.Init(mapManager.TeleportInSprites[intvalfrom1 - 1]);
        mapManager.AddTileToDictionary(new Vector2(x, y), spawnedTile);

        // Add teleport out coordinates to the teleport dictionary
        mapManager.AddTeleportToDictionary(spawnedTile.teleport_index, 0, new Vector2(x, y));
    }

    // -------------------------------------------
    // Helper method to spawn a teleport out tile and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnTeleportOutTile(int x, int y, Vector3 spawnPos, MapManager mapManager, int intvalfrom1) {
        Tile spawnedTile = Instantiate(mapManager.TilePrefab, spawnPos, Quaternion.identity);
        spawnedTile.name = $"Tile ({x} {y})";
        spawnedTile.tileType = ConstantController.TeleportOutType; // Set tile type
        spawnedTile.teleport_index = intvalfrom1; // Set teleport out index
        spawnedTile.teleport_out_coor = new Vector2(x, y); // Set teleport out coordinate

        // Alternate sprite based on position
        spawnedTile.Init(mapManager.TeleportOutSprites[intvalfrom1 - 1]);
        mapManager.AddTileToDictionary(new Vector2(x, y), spawnedTile);

        // Update the teleport dictionary with the teleport out coordinates
        mapManager.AddTeleportToDictionary(spawnedTile.teleport_index, 1, new Vector2(x, y));
    }

    // -------------------------------------------
    // Helper method to spawn an oil tile and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnOilTile(int x, int y, Vector3 spawnPos, MapManager mapManager, int intvalfrom1) {
        Tile spawnedTile = Instantiate(mapManager.TilePrefab, spawnPos, Quaternion.identity);
        spawnedTile.name = $"Tile ({x} {y})";
        spawnedTile.tileType = ConstantController.OilType; // Set tile type
        spawnedTile.oil_dir = intvalfrom1; // Set oil direction

        // Alternate sprite based on position
        spawnedTile.Init(mapManager.OilSprites[intvalfrom1 - 1]);
        mapManager.AddTileToDictionary(new Vector2(x, y), spawnedTile);
    }

    // -------------------------------------------
    // Helper method to spawn a turtle tile and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnTurtle(int x, int y, Vector3 spawnPos, MapManager mapManager, int turtleTypefrom1) {

        Turtle spawnedTurtle = Instantiate(mapManager.TurtlePrefab, spawnPos, Quaternion.identity);

        // Set order in layer to 1
        SpriteRenderer spriteRenderer = spawnedTurtle.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) {
            spriteRenderer.sortingOrder = 1;
        }

        if (turtleTypefrom1 == 1) {
            spawnedTurtle.name = $"Turtle1 ({x} {y})";
            spawnedTurtle.turtleType = turtleTypefrom1;
            
            spawnedTurtle.Init(mapManager.Turtle1Sprites);
            mapManager.updateTurtle1Position(new Vector2(x, y));
        
        } else if (turtleTypefrom1 == 2) {
            spawnedTurtle.name = $"Turtle2 ({x} {y})";
            spawnedTurtle.turtleType = turtleTypefrom1;
            
            spawnedTurtle.Init(mapManager.Turtle2Sprites);
            mapManager.updateTurtle2Position(new Vector2(x, y));
        }
    }

    // -------------------------------------------
    // Helper method to spawn a box and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnBox(int x, int y, Vector3 spawnPos, MapManager mapManager, int boxTypefrom1, int trashTypefrom1) {
        // Spawn the box. Ensure that the prefab is assigned in the Inspector.
        Box spawnedBox = Instantiate(mapManager.BoxPrefab, spawnPos, Quaternion.identity);
        spawnedBox.name = $"Box ({x} {y})";
        spawnedBox.boxType = boxTypefrom1; // Set box type
        spawnedBox.trashType = trashTypefrom1; // Set trash type

        // Set order in layer to 1
        SpriteRenderer spriteRenderer = spawnedBox.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) {
            spriteRenderer.sortingOrder = 1;
        }

        if (boxTypefrom1 == 1 && trashTypefrom1 == 1) {
            int index = Random.Range(0, mapManager.Turtle1Box1Sprites.Length);
            spawnedBox.Init(mapManager.Turtle1Box1Sprites[index]);
        } else if (boxTypefrom1 == 1 && trashTypefrom1 == 2) {
            int index = Random.Range(0, mapManager.Turtle1Box2Sprites.Length);
            spawnedBox.Init(mapManager.Turtle1Box2Sprites[index]);
        } else if (boxTypefrom1 == 1 && trashTypefrom1 == 3) {
            int index = Random.Range(0, mapManager.Turtle1Box3Sprites.Length);
            spawnedBox.Init(mapManager.Turtle1Box3Sprites[index]);
        }

        if (boxTypefrom1 == 2 && trashTypefrom1 == 1) {
            int index = Random.Range(0, mapManager.Turtle2Box1Sprites.Length);
            spawnedBox.Init(mapManager.Turtle2Box1Sprites[index]);
        } else if (boxTypefrom1 == 2 && trashTypefrom1 == 2) {
            int index = Random.Range(0, mapManager.Turtle2Box2Sprites.Length);
            spawnedBox.Init(mapManager.Turtle2Box2Sprites[index]);
        } else if (boxTypefrom1 == 2 && trashTypefrom1 == 3) {
            int index = Random.Range(0, mapManager.Turtle2Box3Sprites.Length);
            spawnedBox.Init(mapManager.Turtle2Box3Sprites[index]);
        }

         if (boxTypefrom1 == 3 && trashTypefrom1 == 1) {
            int index = Random.Range(0, mapManager.BothTurtleBox1Sprites.Length);
            spawnedBox.Init(mapManager.BothTurtleBox1Sprites[index]);
        } else if (boxTypefrom1 == 3 && trashTypefrom1 == 2) {
            int index = Random.Range(0, mapManager.BothTurtleBox2Sprites.Length);
            spawnedBox.Init(mapManager.BothTurtleBox2Sprites[index]);
        } else if (boxTypefrom1 == 3 && trashTypefrom1 == 3) {
            int index = Random.Range(0, mapManager.BothTurtleBox3Sprites.Length);
            spawnedBox.Init(mapManager.BothTurtleBox3Sprites[index]);
        }

        mapManager.AddBoxToDictionary(new Vector2(x, y), spawnedBox);    
        
    }

    // -------------------------------------------
    // Helper method to spawn a power-up and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnPowerUp(int x, int y, Vector3 spawnPos, MapManager mapManager, int powerUpTypefrom0) {
        // Spawn the power-up. Ensure that the prefab is assigned in the Inspector.
        PowerUp spawnedPowerUp = Instantiate(mapManager.PowerUpPrefab, spawnPos, Quaternion.identity);
        spawnedPowerUp.name = $"PowerUp ({x} {y})";
        spawnedPowerUp.powerUpType = powerUpTypefrom0; // Set power-up type

        // Set order in layer to 1
        SpriteRenderer spriteRenderer = spawnedPowerUp.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) {
            spriteRenderer.sortingOrder = 1;
        }

        spawnedPowerUp.Init(mapManager.PowerUpSprites[powerUpTypefrom0]); // Adjust index for array
        mapManager.AddPowerUpToDictionary(new Vector2(x, y), spawnedPowerUp);    
    }

    // -------------------------------------------
    // Helper method to spawn an winGate tile and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnWinGate(int x, int y, Vector3 spawnPos, MapManager mapManager) {
        Tile spawnedTile = Instantiate(mapManager.TilePrefab, spawnPos, Quaternion.identity);
        spawnedTile.name = $"WinGate ({x} {y})";
        spawnedTile.tileType = ConstantController.winGateType; // Set tile type

        // Alternate sprite based on position
        spawnedTile.Init(mapManager.TurtleWingateLock);
        mapManager.AddTileToDictionary(new Vector2(x, y), spawnedTile);
        mapManager.AddWinGateToDictionary(new Vector2(x, y), spawnedTile);
    }


        // -------------------------------------------
    // Helper method to spawn a sand tile and add it to MapManager's dictionary
    // -------------------------------------------
    private void SpawnTutorialTile(int x, int y, Vector3 spawnPos, MapManager mapManager, int tutorialTypefrom1) {
        Tile spawnedTile = Instantiate(mapManager.TilePrefab, spawnPos, Quaternion.identity);
        spawnedTile.name = $"Tile ({x} {y})";
        spawnedTile.tileType = ConstantController.SandType; // Set tile type
        spawnedTile.tutorial_type = tutorialTypefrom1; // Set tutorial type

        // Set the tile sprite
        int index = Random.Range(0, mapManager.SandSprites.Length);
        spawnedTile.Init(mapManager.SandSprites[index]);

        mapManager.AddTileToDictionary(new Vector2(x, y), spawnedTile);
    }
}