using UnityEngine;
using System.Collections;

public class BoxController : MonoBehaviour {
    // Optionally, store the box's grid position.
    private Vector2 currentTileVector;
    private MapManager mapManager;
    private bool isMoving = false;
    public bool noMoreBox = false;

    void Start() {
        mapManager = FindFirstObjectByType<MapManager>();
        if (mapManager == null) {
            // Debug.LogError("MapManager not found in the scene!");
            return;
        }

        currentTileVector = new Vector2(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
        // Snap the box to the grid.
        transform.position = new Vector3(currentTileVector.x, currentTileVector.y, transform.position.z);
    }


    // Update is called once per frame
    void Update() {
        // Check if the box is on the destination tile.
        checkIfOnDestinationTile();
        // Check if the box is on the oil tile.
        checkIfOnOilTile();
    }


    public bool boxGetPushed(Vector2 boxTileVector, Vector2 direction, float moveDuration, Turtle turtle) {

        // Check if the box is already moving.
        if (isMoving) {
            // Debug.Log("Box is already moving!");
            return false;
        }

        // Prevent pushing when the box is currently on an oil tile
        Tile currentTile = mapManager.GetTileAtPosition(currentTileVector);
        if (currentTile != null && currentTile.tileType == ConstantController.OilType) {
            // return false;
            Vector2 oilDir = Vector2.zero;
            switch (currentTile.oil_dir) {
                case 1: oilDir = Vector2.up; break;
                case 2: oilDir = Vector2.right; break;
                case 3: oilDir = Vector2.down; break;
                case 4: oilDir = Vector2.left; break;
            }
            Vector2 slideTarget = currentTileVector + oilDir;
            Tile slideTile = mapManager.GetTileAtPosition(slideTarget);
            bool canSlide = slideTile != null
                && slideTile.tileType != ConstantController.RockType
                && slideTile.tileType != ConstantController.winGateType
                && mapManager.GetBoxAtPosition(slideTarget) == null
                && mapManager.GetPowerUpAtPosition(slideTarget) == null
                && slideTarget != mapManager.turtles1Position
                && slideTarget != mapManager.turtles2Position
                && slideTile.teleport_index == 0;
            if (canSlide) {
                // box would auto-slide, so block push
                return false;
            }
            // otherwise, slide is blocked—allow the push
        }

        // Check if the turtle type is match with the box type
        if (turtle.turtleType != this.GetComponent<Box>().boxType && this.GetComponent<Box>().boxType != 3) {
            // Debug.Log("Box type does not match with turtle type!");
            return false;
        }

        // Calculate the target tile based on the current tile and direction.
        Vector2 nextTileVector = boxTileVector + direction;

        // Check if the next tile is valid and not occupied by another box or it is the rock tile or a turtle or the teleport in/out is there.
        Tile nextTile = mapManager.GetTileAtPosition(nextTileVector);
        if (nextTile == null 
            || nextTile.tileType == ConstantController.RockType
            || nextTile.tileType == ConstantController.winGateType
            || mapManager.GetBoxAtPosition(nextTileVector) != null
            || mapManager.GetPowerUpAtPosition(nextTileVector) != null
            || nextTileVector == mapManager.turtles1Position
            || nextTileVector == mapManager.turtles2Position
            || nextTile.teleport_index != 0) { 
            // Debug.Log("Cannot move the box to the next tile!");
            return false;
        }

        StartCoroutine(this.MoveToTile(nextTileVector, moveDuration));
        return true;
    }


    // Method to check if the box is on a destination tile.
    public void checkIfOnDestinationTile() {
        // Check if the box is already moving.
        if (isMoving) {
            return;
        }
        // Check if the box is on the destination tile.
        Tile currentTile = mapManager.GetTileAtPosition(currentTileVector);
        if (currentTile != null && currentTile.tileType == ConstantController.DestinationType) {
            if (currentTile.trashType == this.GetComponent<Box>().trashType) {
                if (AudioManager.instance != null){
                    AudioManager.instance.PlayBoxSortedSound();    
                }
                Destroy(this.gameObject);
                mapManager.RemoveBoxFromDictionary(currentTileVector);
            }
        }
    }

    // method to check if it is in the oil tile, if then move the box in the direction of the oil
    public void checkIfOnOilTile() {
        // Check if the box is already moving.
        if (isMoving) {
            return;
        }

        Tile currentTile = mapManager.GetTileAtPosition(currentTileVector);
        if (currentTile != null && currentTile.tileType == ConstantController.OilType) {
            Vector2 direction = new Vector2(0, 0);
            switch (currentTile.oil_dir) {
                case 1:
                    direction = new Vector2(0, 1);
                    break;
                case 2:
                    direction = new Vector2(1, 0);
                    break;
                case 3:
                    direction = new Vector2(0, -1);
                    break;
                case 4:
                    direction = new Vector2(-1, 0);
                    break;
            }
            // check if the next tile is valid and not occupied by another box or it is the rock tile or a turtle or the teleport in/out is there.
            Tile nextTile = mapManager.GetTileAtPosition(currentTileVector + direction);
            if (nextTile == null 
                || nextTile.tileType == ConstantController.RockType
                || mapManager.GetBoxAtPosition(currentTileVector + direction) != null
                || currentTileVector + direction == mapManager.turtles1Position
                || currentTileVector + direction == mapManager.turtles2Position
                || nextTile.teleport_index != 0) { 
                // Debug.Log("Cannot move the box to the next tile!");
                return;
            }
            // Move the box in the direction of the oil
            StartCoroutine(this.MoveToTile(currentTileVector + direction, ConstantController.oilDuration));
        }
    }


    // Smoothly moves the box to the target tile.
    public IEnumerator MoveToTile(Vector2 targetTileVector, float moveDuration) {
        if (isMoving) {
            yield break; // Prevent starting a new move if already moving
        }
        isMoving = true;

        // Update the map manager box dictionary with the new position
        mapManager.RemoveBoxFromDictionary(currentTileVector);
        currentTileVector = targetTileVector;
        mapManager.AddBoxToDictionary(targetTileVector, this.GetComponent<Box>());
        // print all the boxes in the dictionary
        // mapManager.printAllBoxes();

        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(targetTileVector.x, targetTileVector.y, transform.position.z);
        float elapsedTime = 0f;
        
        while (elapsedTime < moveDuration) {
            transform.position = Vector3.Lerp(startPos, endPos, elapsedTime / moveDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = endPos;

        isMoving = false;
    }
}