using UnityEngine;
using UnityEngine.SceneManagement;

public class WinManager : MonoBehaviour
{
    public void Continue() {
        // Unlock next level
        int currentIndex   = PlayerPrefs.GetInt("CurrentLevelIndex", 1);
        int unlockedLevel  = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (currentIndex >= unlockedLevel) {
            PlayerPrefs.SetInt("UnlockedLevel", currentIndex + 1);
            PlayerPrefs.Save();
        }

        // Direct to level menu
        SceneManager.LoadScene("Level Menu");
    }
}
