
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class MovementSpeedSettings : MonoBehaviour
{
    public DynamicMoveProvider move_provider;
    public Slider movement_speed_slider;

    private const string SPEED_KEY = "MovementSpeed";
    private const float DEFAULT_SPEED = 2.5f;

    void Start()
    {
        // Load the movement speed that the player saved
        float saved_speed = PlayerPrefs.GetFloat(SPEED_KEY, DEFAULT_SPEED);

        // Apply the saved speed to the player
        SetMovementSpeed(saved_speed);

        // Make the slider show the saved speed
        if (movement_speed_slider != null)
        {
            movement_speed_slider.SetValueWithoutNotify(saved_speed);
        }
    }

    // Change the movement speed when the player moves the slider
    public void SetMovementSpeed(float speed)
    {
        if (move_provider != null)
        {
            move_provider.moveSpeed = speed;
        }

        // Save the player's movement speed
        PlayerPrefs.SetFloat(SPEED_KEY, speed);
        PlayerPrefs.Save();

        Debug.Log("Movement speed saved: " + speed);
    }
}
