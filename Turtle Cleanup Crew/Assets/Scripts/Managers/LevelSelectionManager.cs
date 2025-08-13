using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public class LevelSelectionManager : MonoBehaviour{
   public Button[] buttons;
   public GameObject levelButtons;
   string imagePath;
   private void Awake() {
        ButtonsToArray();
        RefreshButtons();
   }
    public void OpenLevel(string levelPathParam) {

        LevelDirectManager.GetLevelPath(levelPathParam);
        SceneManager.LoadScene("In Game");
    }
    public void SetCurrentLevelIndex(int index) {
        PlayerPrefs.SetInt("CurrentLevelIndex", index);
        PlayerPrefs.Save();
        LevelDirectManager.GetBackground(index);
    }
    
    public void Back() {
        SceneManager.LoadScene("Main Menu");
    }

    public void OpenTestLevel() {
        SceneManager.LoadScene("In Game");
    }

    void ButtonsToArray() {
        int childCount = levelButtons.transform.childCount;
        buttons = new Button[childCount];
        for (int i = 0; i < childCount; i++) {
            buttons[i] = levelButtons.transform.GetChild(i).gameObject.GetComponent<Button>();
        }
    }
    private void RefreshButtons()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        if (unlockedLevel > buttons.Length) {
            unlockedLevel = buttons.Length;
        }
        for (int i = 0; i < buttons.Length; i++) {
            buttons[i].interactable = false;
        }
        for (int i = 0; i < unlockedLevel; i++) {
            buttons[i].interactable = true;
        }
    }
}
