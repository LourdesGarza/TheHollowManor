
using UnityEngine;
using UnityEngine.SceneManagement;

public class HauntedMenuActions : MonoBehaviour
{
    // Scene that loads when the player starts the game.
    [SerializeField] private string gameplayScene = "Foyer";

    // Position where the player spawns in the Foyer.
    [SerializeField] private Vector3 spawnPosition =
        new Vector3(5f, -0.008f, -0.156f);

    // Prevents multiple scene transitions.
    private bool isLoading = false;

    // Called when the Start Game button is pressed.
    public void EnterManor()
    {
        // Prevent duplicate scene loading.
        if (isLoading)
            return;

        // Check whether the Foyer scene exists.
        if (!Application.CanStreamedLevelBeLoaded(gameplayScene))
        {
            Debug.LogError("Scene not found: " + gameplayScene);
            return;
        }

        // Save the player's spawn position.
        PlayerPrefs.SetFloat("SpawnX", spawnPosition.x);
        PlayerPrefs.SetFloat("SpawnY", spawnPosition.y);
        PlayerPrefs.SetFloat("SpawnZ", spawnPosition.z);

        // Tell SpawnManager to use the saved position.
        PlayerPrefs.SetInt("UseSpawnPosition", 1);
        PlayerPrefs.Save();

        // Prevent another transition.
        isLoading = true;

        // Load the Foyer scene.
        SceneManager.LoadScene(gameplayScene);
    }

    // Called when the Quit button is pressed.
    public void LeaveManor()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
