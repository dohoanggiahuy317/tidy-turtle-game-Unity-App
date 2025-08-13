using UnityEngine;

public class ConstantController : MonoBehaviour {
    public static ConstantController instance;

    // Constants for the game
    public const float moveDuration = 0.2f; // Time (in seconds) for movement between tiles
    public const float oilDuration = 0.2f; // Time (in seconds) for movement between tiles
    public const int turtle1Type = 1; // Type of turtle 1
    public const int turtle2Type = 2; // Type of turtle 2
    public const string SandType = "Sand"; // Type of string
    public const string RockType = "Rock"; // Type of string
    public const string DestinationType = "Destination"; // Type of string
    public const string TeleportInType = "TeleportIn"; // Type of string
    public const string TeleportOutType = "TeleportOut"; // Type of string
    public const string OilType = "Oil"; // Type of string
    public const string PowerUpType = "PowerUp"; // Type of string
    public const string winGateType = "WinGate"; // Type of string



    // Dictionary to map key code to press down with power up number
    public const int powerUpCount = 5; // Number of power-ups
    public const int powerUp1 = 0; // Power-up 1
    public const int powerUp2 = 1; // Power-up 2
    public const int powerUp3 = 2; // Power-up 3
    public const int powerUp4 = 3; // Power-up 4
    public const int powerUp5 = 4; // Power-up 5

    public const int TutorialType1 = 1; // Type of tutorial 1
    public const int TutorialType2 = 2; // Type of tutorial 2
    public const int TutorialType3 = 3; // Type of tutorial 3
    public const int TutorialType4 = 4; // Type of tutorial 4

    private void Awake() {
        if (instance == null) {
            instance = this;
        } else {
            Destroy(gameObject);
        }
    }
}
