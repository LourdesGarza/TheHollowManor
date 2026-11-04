
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    private void Start()
    {
        // Check whether a spawn position was saved.
        if (PlayerPrefs.GetInt("UseSpawnPosition", 0) == 0)
            return;

        // Retrieve the saved position.
        float x = PlayerPrefs.GetFloat("SpawnX");
        float y = PlayerPrefs.GetFloat("SpawnY");
        float z = PlayerPrefs.GetFloat("SpawnZ");

        // Get the desired spawn position.
        Vector3 spawnPosition = new Vector3(x, y, z);

        // Move the XR Origin to the saved position.
        transform.position = spawnPosition;

        // Clear the saved spawn request.
        PlayerPrefs.SetInt("UseSpawnPosition", 0);
        PlayerPrefs.Save();
    }
}
