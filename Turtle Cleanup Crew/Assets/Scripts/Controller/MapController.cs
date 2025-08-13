using UnityEngine;
using UnityEngine.UI;

public class MapController : MonoBehaviour
{
    [Header("References")]
    public MapManager mapManager;                  // assign in Inspector or will be auto‐found

    [Header("Tutorial UI Elements")]
    [Tooltip("UI elements for tutorial popups.  Element at index (tutorial_type-1) will be activated.")]
    public GameObject[] tutorialUIElements;

    private int currentLevel;

    void Start()
    {
        // Find MapManager if not set
        if (mapManager == null)
            mapManager = FindObjectOfType<MapManager>();
        if (mapManager == null)
            Debug.LogError("MapController: No MapManager found in scene.");


        // Read current level (make sure you set this elsewhere via PlayerPrefs)
        currentLevel = PlayerPrefs.GetInt("CurrentLevelIndex", 1);

        // Hide all tutorial UIs at start
        foreach (var go in tutorialUIElements)
            go.SetActive(false);
    }

    void Update()
    {
        if (currentLevel != 1) return;

        CheckAndShowTutorial(mapManager.turtles1Position);
        CheckAndShowTutorial(mapManager.turtles2Position);
    }

    private void CheckAndShowTutorial(Vector2 turtlePos)
    {
        Debug.Log($"MapController: Checking tutorial for turtle at position {turtlePos}");
        Tile tile = mapManager.GetTileAtPosition(turtlePos);
        if (tile != null && tile.tutorial_type > 0)
        {
            int uiIndex = tile.tutorial_type - 1;
            if (uiIndex >= 0 && uiIndex < tutorialUIElements.Length)
            {
                tutorialUIElements[uiIndex].SetActive(true);
            }
            else
            {
                Debug.LogWarning($"MapController: tutorial_type {tile.tutorial_type} out of range for UI array.");
            }
        }
    }
}