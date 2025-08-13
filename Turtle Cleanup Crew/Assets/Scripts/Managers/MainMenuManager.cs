using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
     [SerializeField] GameObject SettingsMenu;
    public void PlayGame() {
        SceneManager.LoadSceneAsync(1);
    }

    public void OpenSettings() {
        SettingsMenu.SetActive(true);
    }

    public void CloseSettings() {
        SettingsMenu.SetActive(false);
    }

    public void UnlockAllLevels() {
        PlayerPrefs.SetInt("UnlockedLevel", 10);
        PlayerPrefs.Save();
    }

    public void ResetProgress() {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
