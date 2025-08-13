using UnityEngine;
using System.Collections.Generic;

public class Turtle : MonoBehaviour {

    public int turtleType; // 1 = turtle1, 2 = turtle2, etc.

    public void Init(Sprite image) {
        GetComponent<SpriteRenderer>().sprite = image;
    }

    public void Start() {
    }

}
