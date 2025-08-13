using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour {
    public int boxType;  // 1 = box for turtle 1, 2 = box for turtle 2, 3 = box for both
    public int trashType; // 1 = recycle, 2 = landfull, 3 = decompose


    public void Init(Sprite image) {
        GetComponent<SpriteRenderer>().sprite = image;
    }
}
