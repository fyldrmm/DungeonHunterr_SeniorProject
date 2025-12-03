using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryManager : MonoBehaviour
{
    public void LoadMainMenu()
    {
        // Reset TimeScale in case it was paused
        Time.timeScale = 1f;
        
        // Load the Main Menu
        SceneManager.LoadScene("MainMenu");

        SaveManager.SaveGame();
    }
}