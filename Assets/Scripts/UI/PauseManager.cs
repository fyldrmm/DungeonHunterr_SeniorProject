using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pausePanel;
    public GameObject settingsPanel;
    public GameObject tutorialPanel;

    private bool isPaused = false;

    void Start()
    {
        if (pausePanel) pausePanel.SetActive(false);
        if (settingsPanel) settingsPanel.SetActive(false);
        if (tutorialPanel) tutorialPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Freezes the game
        if (pausePanel) pausePanel.SetActive(true);
        
        if (settingsPanel) settingsPanel.SetActive(false);
        if (tutorialPanel) tutorialPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Unfreezes the game
        if (pausePanel) pausePanel.SetActive(false);
    }


    public void OpenSettings()
    {
        if (settingsPanel) 
        {
            settingsPanel.SetActive(true);
            pausePanel.SetActive(false); // Hide main pause menu
        }
    }

    public void OpenTutorial()
    {
        if (tutorialPanel) 
        {
            tutorialPanel.SetActive(true);
            pausePanel.SetActive(false);
        }
    }

    public void CloseSubMenu()
    {
        // Return to main pause menu
        if (settingsPanel) settingsPanel.SetActive(false);
        if (tutorialPanel) tutorialPanel.SetActive(false);
        if (pausePanel) pausePanel.SetActive(true);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f; // unpause when chaning scene
        SceneManager.LoadScene("MainMenu");
    }
}