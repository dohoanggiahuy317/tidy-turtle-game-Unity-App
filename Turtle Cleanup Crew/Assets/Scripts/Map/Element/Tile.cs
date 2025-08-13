using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class Tile : MonoBehaviour {
    public string tileType;

    // if the tile is a destination tile, this will be the type of trash
    public int trashType;

    // if the tile is a teleport tile, this will be the index of the teleport
    public int teleport_index;
    public Vector2 teleport_in_coor;
    public Vector2 teleport_out_coor;

    // if the tile is a oil tile, this will be the direction of the oil
    // 1 = up, 2 = down, 3 = left, 4 = right
    public int oil_dir;

    // win gate type
    public int win_gate_type;

    // Tutorial type
    public int tutorial_type;

    // Start is called before the first frame update
    void Start() {
        Vector2 teleport_in_coor = new Vector2(-1, -1);
        Vector2 teleport_out_coor = new Vector2(-1, -1);
    }

    public void Init(Sprite image) {
        GetComponent<SpriteRenderer>().sprite = image;
    }
}