using UnityEngine;
using System.Collections;
using System.Collections.Generic;


[RequireComponent(typeof(Animator))]
public class TurtleControl : MonoBehaviour {

    // ====================================================================================
    // ====================================================================================
    // ====================================================================================
    // ================================ VARIABLES =========================================
    // ====================================================================================
    // ====================================================================================
    // ====================================================================================


    // [Tooltip("Time (in seconds) for movement between tiles.")]
    public float moveDuration = ConstantController.moveDuration;

    // Variables to track the turtle's state.
    private bool boxPushed = true;
    private bool isMoving = false;
    private Dictionary<int, bool> powerUpActiveDictionary = new Dictionary<int, bool> {
        {ConstantController.powerUp1, false},
        {ConstantController.powerUp2, false},
        {ConstantController.powerUp3, false},
        {ConstantController.powerUp4, false},
        {ConstantController.powerUp5, false}
    };
    // set all to false
    
    private Vector2 currentTileVector;
    private MapManager mapManager;
    private bool isStandingOnWinGate;
    private bool isNoMoreBox;

    
    [Header("Animator")]
    public RuntimeAnimatorController animatorController;
    private Animator _anim;



    // ====================================================================================
    // ====================================================================================
    // ====================================================================================
    // ================================ START + UPDATE ====================================
    // ====================================================================================
    // ====================================================================================
    // ====================================================================================


    void Start() {
        // Find the MapManager in the scene.
        mapManager = FindFirstObjectByType<MapManager>();
        if (mapManager == null) {
            // Debug.LogError("MapManager not found in the scene!");
            return;
        }

        _anim = GetComponent<Animator>();
        _anim.runtimeAnimatorController = animatorController;
        // Push turtle type into the Animator.
        _anim.SetInteger("turtleNum", GetComponent<Turtle>().turtleType);


        isStandingOnWinGate = false;
        isNoMoreBox = false;

        // Initialize current tile based on the turtle's starting position.
        currentTileVector = new Vector2(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
        transform.position = new Vector3(currentTileVector.x, currentTileVector.y, transform.position.z);
    }

    void Update() {

        // Ensure the Animator always has the latest turtle type.
        _anim.SetInteger("turtleNum", GetComponent<Turtle>().turtleType);
        _anim.SetBool("powerUp", powerUpActiveDictionary[ConstantController.powerUp1]);
        _anim.SetBool("isMoving", isMoving);

        if (isMoving) {
            return; // If the turtle is currently moving, skip the update.
        }

        CheckBoxesAndUpdateWinGate();
        CheckStandingOnWinGate();
        CheckWinCondition();

        if (!isStandingOnWinGate) {
             // Check if the turtle is on a teleport tile.
            checkIfOnTeleportTile(this.GetComponent<Turtle>().turtleType);

            // Otherwise listen to the AWSD input.
            if (!isMoving) {

                // Read AWSD input.
                Vector2 direction = getDirection();

                if (direction != Vector2.zero) {

                    // Calculate the target tile based on the current tile and direction.
                    Vector2 targetTileVector = currentTileVector + direction;
                    Tile targetTile = mapManager.GetTileAtPosition(targetTileVector);

                    // Check if the target tile exists in the map.
                    if (targetTile != null) {
                        tileEffectHandler(targetTile, direction, this.GetComponent<Turtle>().turtleType);
                    } else {
                        // Debug.Log("No tile at position: " + targetTileVector);
                    }
                }
            }
        }
    }

    // ====================================================================================
    // ====================================================================================
    // ====================================================================================
    // ================================ MOVING MEC ========================================
    // ====================================================================================
    // ====================================================================================
    // ====================================================================================

    // Method to get the direction based on AWSD input.
    // Returns a Vector2 representing the direction.
    private Vector2 getDirection() {
        Vector2 direction = Vector2.zero;
        var turtle = this.GetComponent<Turtle>();

        // Player 1 uses A/W/S/D
        if (turtle.turtleType == 1) {
            if (Input.GetKey(KeyCode.W))
                direction = Vector2.up;
            else if (Input.GetKey(KeyCode.S))
                direction = Vector2.down;
            else if (Input.GetKey(KeyCode.A)) {
                direction = Vector2.left;
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else if (Input.GetKey(KeyCode.D)) {
                direction = Vector2.right;
                transform.localScale = new Vector3(1, 1, 1);
            }
        }
        // Player 2 uses arrows
        else if (turtle.turtleType == 2) {
            if (Input.GetKey(KeyCode.UpArrow))
                direction = Vector2.up;
            else if (Input.GetKey(KeyCode.DownArrow))
                direction = Vector2.down;
            else if (Input.GetKey(KeyCode.LeftArrow)) {
                direction = Vector2.left;
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else if (Input.GetKey(KeyCode.RightArrow)) {
                direction = Vector2.right;
                transform.localScale = new Vector3(1, 1, 1);
            }
        }

        return direction;
    }


    // Method to handle tile effects based on the tile type.
    private void tileEffectHandler(Tile targetTile, Vector2 direction, int turtleType) {
        // Check the tile type and perform actions accordingly.
        Vector2 targetTileVector = targetTile.transform.position;

        // CASE 0: check if the another turtle is on the same tile
        if (turtleType == ConstantController.turtle1Type && targetTileVector == mapManager.turtles2Position) {
            return;
        } else if (turtleType == ConstantController.turtle2Type && targetTileVector == mapManager.turtles1Position) {
            return;
        }

        if (targetTile.tileType == ConstantController.winGateType) {
            if (!isNoMoreBox) {
                // Debug.Log("There are still boxes to be placed!");
                return;
            }
        }

        // CASE 1: Check if the target tile is not a rock tile.
        if (targetTile.tileType != ConstantController.RockType) {
            // CASE 1.1: Check if the target tile is occupied by a box.
            Box box = mapManager.GetBoxAtPosition(targetTileVector);
            if (box != null) {
                BoxController boxController = box.GetComponent<BoxController>();

                // If power‑up1 is active, destroy the box.
                if (powerUpActiveDictionary[ConstantController.powerUp1]) {
                    if (AudioManager.instance != null){
                        AudioManager.instance.PlayDestroyBoxWithPU();
                    }
                    Destroy(box.gameObject);
                    mapManager.RemoveBoxFromDictionary(targetTileVector);
                    // Reset turtle sprite
                    var sr = this.GetComponent<SpriteRenderer>();
                    sr.sprite = (turtleType == ConstantController.turtle1Type)
                        ? mapManager.Turtle1Sprites
                        : mapManager.Turtle2Sprites;
                    powerUpActiveDictionary[ConstantController.powerUp1] = false;
                } else {
                    // Try to push the box
                    boxPushed = boxController.boxGetPushed(targetTileVector, direction, moveDuration, this.GetComponent<Turtle>());
                    if (!boxPushed) return;
                }
            }

            // CASE 1.2: Check if the target tile has a power‑up.
            PowerUp powerUp = mapManager.GetPowerUpAtPosition(targetTileVector);
            if (powerUp != null) {
                Destroy(powerUp.gameObject);
                mapManager.RemovePowerUpFromDictionary(targetTileVector);
                if (AudioManager.instance != null){
                    AudioManager.instance.PlayPowerUpConsumption();
                }
                var sr = this.GetComponent<SpriteRenderer>();
                // sr.sprite = (turtleType == ConstantController.turtle1Type)
                //     ? mapManager.Turtle1SuperSprites
                //     : mapManager.Turtle2SuperSprites;
                activatePowerUpHelper(this.GetComponent<Turtle>(), powerUp.powerUpType);
            }

            // Move the turtle
            StartCoroutine(MoveToTile(targetTileVector, turtleType));
            Physics.SyncTransforms(); // ensure physics engine sees the updated transform
        }

        // CASE 2: Check if the target tile is a rock tile.
        if (targetTile.tileType == ConstantController.RockType) {
            // Debug.Log("There is a rock here!");
        }
    }

    // ====================================================================================
    // ====================================================================================
    // ====================================================================================
    // ============================= TELEPORT + MOVE ======================================
    // ====================================================================================
    // ====================================================================================
    // ====================================================================================

    // check if turtle is on teleport tile
    private void checkIfOnTeleportTile(int turtleType) {
        Tile currentTile = mapManager.GetTileAtPosition(currentTileVector);

        // Check if the current tile is a teleport tile.
        if (currentTile != null && currentTile.tileType == ConstantController.TeleportInType) {
            // teleport the turtle to the other teleport tile
           
            // Debug.Log("Teleporting to: " + currentTile.teleport_out_coor);
            int teleportIndex = currentTile.teleport_index;
            Vector2 teleportTileVector = new Vector2(-1, -1);
            Vector2[] teleport = mapManager.GetTeleportAtIndex(teleportIndex);
            if (teleport != null) {
                teleportTileVector = teleport[1];
            } else {
                // Debug.Log("Teleport tile not found!");
                return;
            }

            // Check if the teleport tile is occupied by another turtle.
            if (turtleType == ConstantController.turtle1Type && teleportTileVector == mapManager.turtles2Position) {
                // Debug.Log("There is another turtle here!");
                return;
            } else if (turtleType == ConstantController.turtle2Type && teleportTileVector == mapManager.turtles1Position) {
                // Debug.Log("There is another turtle here!");
                return;
            }
        
            // Debug.Log("Teleporting to: " + teleportTileVector);
            StartCoroutine(MoveToTile(teleportTileVector, turtleType));
        }
    }



    // Coroutine for smooth movement between tiles.
    IEnumerator MoveToTile(Vector2 targetTileVector, int turtleType) {
        isMoving = true;

        // Update the current tile vector to the target tile vector.
        currentTileVector = targetTileVector;

        // Update the map manager with the new turtle position.
        if (turtleType == ConstantController.turtle1Type) {
            mapManager.turtles1Position = targetTileVector;
        } else if (turtleType == ConstantController.turtle2Type) {
            mapManager.turtles2Position = targetTileVector;
        }
        
        // Calculate the start and end positions for the movement.
        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(targetTileVector.x, targetTileVector.y, transform.position.z);
        float elapsedTime = 0f;

        // Check if the target tile is occupied by a box.
        while (elapsedTime < moveDuration) {
            transform.position = Vector3.Lerp(startPos, endPos, elapsedTime / moveDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Update the turtle's position to the target tile.
        transform.position = endPos;
        
        // return back the isMoving variable to false
        isMoving = false;
    }

    // ====================================================================================
    // ====================================================================================
    // ====================================================================================
    // ================================ POWER UP + ========================================
    // ====================================================================================
    // ====================================================================================
    // ====================================================================================

    // method to activate the power up of the turtle
    private void activatePowerUpHelper(Turtle thisTurtle, int powerUpType) {
        // Debug.Log("Player 1 activated power up!");
        this.powerUpActiveDictionary[powerUpType] = true;
    }


    // ====================================================================================
    // ====================================================================================
    // ====================================================================================
    // ================================ WINING ========================================
    // ====================================================================================
    // ====================================================================================
    // ====================================================================================

    // Function to check if the box dictionary is empty and update the win gate assets accordingly.
    private void CheckBoxesAndUpdateWinGate() {
        // If there are no more boxes in the dictionary.
        if (mapManager.boxesDictionary.Count == 0) {
            isNoMoreBox = true;
            // Iterate through each win gate tile in the winGateDictionary.
            foreach (var winGatePair in mapManager.winGateDictionary)
            {
                // Assuming the value is a Tile with a SpriteRenderer component.
                SpriteRenderer sr = winGatePair.Value.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    // Update the sprite with the new win gate asset.
                    sr.sprite = mapManager.TurtleWingateUnlock;
                }
            }
        }
    }

    private void CheckStandingOnWinGate() {
        if (mapManager.GetTileAtPosition(mapManager.turtles1Position).tileType == ConstantController.winGateType &&
            mapManager.GetTileAtPosition(mapManager.turtles2Position).tileType == ConstantController.winGateType &&
            isNoMoreBox) {
            isStandingOnWinGate = true;
        }
    }
    private void CheckWinCondition() {
        if (isStandingOnWinGate && isNoMoreBox) {
            // Show the win popup.
            mapManager.winPopup.SetActive(true);
        }
    }
}