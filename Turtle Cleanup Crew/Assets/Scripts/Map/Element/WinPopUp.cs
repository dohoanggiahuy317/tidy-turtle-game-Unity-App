using UnityEngine;

public class WinPopUp : MonoBehaviour
{
    private void OnEnable()
    {
        if(AudioManager.instance != null)
        {
            AudioManager.instance.PlayWinSound();
        }
    }
}
