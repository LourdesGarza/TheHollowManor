
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingSequence : MonoBehaviour
{
    // Eleanor's ghost in the final room.
    public GameObject eleanor;

    // Canvas containing both ending panels.
    public GameObject endingCanvas;

    // Eleanor's final dialogue panel.
    public GameObject endingBackground;

    // Victory screen.
    public GameObject victoryPanel;

    // The player's VR camera.
    public Transform playerCamera;

    // Distance between the player and the canvas.
    public float displayDistance = 1f;

    // Prevents the ending from triggering twice.
    private bool hasTriggered = false;

    void Start()
    {
        endingCanvas.SetActive(false);
        endingBackground.SetActive(true);
        victoryPanel.SetActive(false);
        eleanor.SetActive(true);
    }

    void OnTriggerEnter(Collider other)
    {
        // Only allow the player to trigger the ending.
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            ShowEnding();
        }
    }

    public void ShowEnding()
    {
        // Position the canvas in front of the player.
        endingCanvas.transform.position =
            playerCamera.position +
            playerCamera.forward * displayDistance;

        // Match the camera's rotation.
        endingCanvas.transform.rotation =
            playerCamera.rotation;

        // Display Eleanor's final message.
        endingCanvas.SetActive(true);
        endingBackground.SetActive(true);
        victoryPanel.SetActive(false);
    }

    public void ShowVictory()
    {
        // Hide Eleanor's dialogue.
        endingBackground.SetActive(false);

        // Make Eleanor disappear.
        eleanor.SetActive(false);

        // Display the victory screen.
        victoryPanel.SetActive(true);

        Debug.Log("The player escaped Hollow Manor!");
    }

    public void ReturnToMainMenu()
    {
        // Reset collected letters and keys.
        InventoryManager.ResetInventory();

        // Reset the kitchen puzzle.
        DoorTrigger.kitchenPuzzleCompleted = false;

        // Clear the previous spawn position.
        PlayerPrefs.DeleteKey("UseSpawnPosition");
        PlayerPrefs.Save();

        // Return to the main menu.
        SceneManager.LoadScene("MainMenu");
    }
}
