using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject helpMenu;
    
    public void Pause() {
        pauseMenu.SetActive(true);
        Time.timeScale = 0;
    }

    public void Help() {
        helpMenu.SetActive(true);
        Time.timeScale = 0;
    }

    public void ExitHelp() {
        helpMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void Exit() {
        SceneManager.LoadScene("Level Menu");
        Time.timeScale = 1;
    }

    public void Resume() {
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void Restart() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }
}
