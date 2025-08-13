using UnityEngine;
using System.IO;

public class LevelDirectManager : MonoBehaviour {
    public static string levelPath = Path.Combine(Application.streamingAssetsPath, "Map", "test.txt");
    public static string backgroundPath = Path.Combine(Application.streamingAssetsPath, "Map", "Background.png");
    
    public static string GetLevelPath(string levelPath)
    {
        LevelDirectManager.levelPath = Path.Combine(Application.streamingAssetsPath, "Map", levelPath);
        return levelPath;
    }

    public static string GetBackground(int index)
    {
        if (index == -1) { //this has been change from level 1 to -1 as the pop up of tutorial will be shown
            backgroundPath = Path.Combine(Application.streamingAssetsPath, "Map", "AltTutorialBackground.png");
        } else {
            backgroundPath = Path.Combine(Application.streamingAssetsPath, "Map", "Background.png");
        }
        return backgroundPath;
    }

}
