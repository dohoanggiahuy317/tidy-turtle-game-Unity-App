using UnityEngine;

public class PowerUp : MonoBehaviour {
    public int powerUpType; // 1 = strong

    public void Init(Sprite image) {
        GetComponent<SpriteRenderer>().sprite = image;
    }
}
