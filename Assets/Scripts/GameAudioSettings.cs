
using UnityEngine;

// Controls the game's master volume.
public class GameAudioSettings : MonoBehaviour
{
    // Runs when the scene starts.
    void Start()
    {
        // Load the saved volume, or use 100%.
        float savedVolume = PlayerPrefs.GetFloat(
            "MasterVolume", 1f
        );

        // Apply the saved volume.
        AudioListener.volume = savedVolume;
    }

    // Called when the volume slider changes.
    public void SetMasterVolume(float volume)
    {
        // Change the game's volume.
        AudioListener.volume = volume;

        // Save the volume for future sessions.
        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }
}
