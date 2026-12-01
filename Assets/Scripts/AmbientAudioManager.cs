
using UnityEngine;
using UnityEngine.SceneManagement;

public class AmbientAudioManager : MonoBehaviour
{
    // Keeps track of the existing audio manager.
    private static AmbientAudioManager instance;

    void Awake()
    {
        // Prevent duplicate background audio.
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // Keep the audio playing between scenes.
        DontDestroyOnLoad(gameObject);

        // Detect when the player changes scenes.
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Stop the horror ambience when the player
        // reaches the final room or main menu.
        if (scene.name == "FinalRoom" ||
            scene.name == "MainMenu")
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        // Remove the scene loading event.
        SceneManager.sceneLoaded -= OnSceneLoaded;

        // Clear the saved instance.
        if (instance == this)
        {
            instance = null;
        }
    }
}
