
using UnityEngine;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    // Master volume slider in the settings menu.
    public Slider volumeSlider;

    void Start()
    {
        // Load the saved volume.
        // Default to 70% if no setting has been saved.
        float savedVolume =
            PlayerPrefs.GetFloat("MasterVolume", 0.7f);

        // Apply the saved volume to the game.
        AudioListener.volume = savedVolume;

        // Update the slider to match the saved volume.
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(savedVolume);
        }
    }

    // Called whenever the player moves the slider.
    public void SetVolume(float volume)
    {
        // Control the overall game volume.
        AudioListener.volume = Mathf.Clamp01(volume);

        // Save the player's volume preference.
        PlayerPrefs.SetFloat(
            "MasterVolume", AudioListener.volume);

        PlayerPrefs.Save();
    }
}
