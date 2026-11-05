
using UnityEngine;
using UnityEngine.SceneManagement;

public class FloatingMenuController : MonoBehaviour
{
    // Reference to the floating MENU button.
    [SerializeField] private GameObject floatingPauseButton;

    // Reference to the pause menu panel.
    [SerializeField] private GameObject menuPanel;

    // Reference to the settings panel.
    [SerializeField] private GameObject settingsPanel;

    // Name of the main menu scene.
    [SerializeField] private string mainMenuScene = "MainMenu";

    // Tracks whether the game is paused.
    private bool isPaused = false;

    void Start()
    {
        // Make sure the game starts normally.
        Time.timeScale = 1f;

        // Show the floating MENU button.
        if (floatingPauseButton != null)
            floatingPauseButton.SetActive(true);

        // Hide the pause menu.
        if (menuPanel != null)
            menuPanel.SetActive(false);

        // Hide the settings panel.
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // Opens or closes the pause menu.
    public void ToggleMenu()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    // Opens the pause menu.
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        // Hide the floating MENU button.
        if (floatingPauseButton != null)
            floatingPauseButton.SetActive(false);

        // Show the pause menu.
        if (menuPanel != null)
            menuPanel.SetActive(true);
    }

    // Resumes the game.
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        // Show the floating MENU button again.
        if (floatingPauseButton != null)
            floatingPauseButton.SetActive(true);

        // Hide both panels.
        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // Used by the Resume button.
    public void CloseMenu()
    {
        ResumeGame();
    }

    // Opens the settings panel.
    public void OpenSettings()
    {
        // Keep the floating MENU button hidden.
        if (floatingPauseButton != null)
            floatingPauseButton.SetActive(false);

        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    // Returns to the pause menu.
    public void BackToPauseMenu()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (menuPanel != null)
            menuPanel.SetActive(true);
    }

    // Returns to the main menu scene.
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}
