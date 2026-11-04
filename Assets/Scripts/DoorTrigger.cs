
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorTrigger : MonoBehaviour
{
    // Name of the scene we want to load.
    [SerializeField] private string sceneToLoad = "Library";

    // Position where the player should spawn.
    [SerializeField] private Vector3 spawnPosition =
        new Vector3(-0.11f, 1f, -0.315f);

    // Prevents the scene from loading multiple times.
    private bool isLoading = false;

    private void OnTriggerEnter(Collider other)
    {
        // Only allow the player to activate the trigger.
        if (!other.CompareTag("Player"))
            return;

        // Prevent duplicate transitions.
        if (isLoading)
            return;

        // Check that the scene exists.
        if (!Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.LogError("Scene not found: " + sceneToLoad);
            return;
        }

        // Save the spawn position before changing scenes.
        PlayerPrefs.SetFloat("SpawnX", spawnPosition.x);
        PlayerPrefs.SetFloat("SpawnY", spawnPosition.y);
        PlayerPrefs.SetFloat("SpawnZ", spawnPosition.z);
        PlayerPrefs.SetInt("UseSpawnPosition", 1);
        PlayerPrefs.Save();

        // Prevent another transition.
        isLoading = true;

        // Load the Library scene.
        SceneManager.LoadScene(sceneToLoad);
    }
}
