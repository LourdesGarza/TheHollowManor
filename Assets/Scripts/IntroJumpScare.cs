
using System.Collections;
using UnityEngine;

public class IntroJumpScare : MonoBehaviour
{
    // Ghost used for the introduction.
    public GameObject ghost;

    // Audio source used for the jumpscare sound.
    public AudioSource jumpscareAudio;

    // The player's VR camera.
    public Transform playerCamera;

    // Canvas containing the introduction letter.
    public GameObject letterCanvas;

    // Distance between the ghost and player.
    public float distanceFromPlayer = 1.5f;

    // How long the ghost appears.
    public float ghostDuration = 2f;

    // Distance between the letter and player.
    public float letterDistance = 0.8f;

    // Prevent the introduction from repeating
    // when the player returns to the foyer.
    private static bool hasTriggered = false;

    void Start()
    {
        // Hide the ghost.
        ghost.SetActive(false);

        // Hide the letter.
        letterCanvas.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the player entered the trigger.
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            StartCoroutine(PlayIntro());
        }
    }

    IEnumerator PlayIntro()
    {
        // Get the direction the player is facing.
        Vector3 forward = playerCamera.forward;

        forward.y = 0f;
        forward.Normalize();

        // Position the ghost in front of the player.
        Vector3 ghostPosition =
            playerCamera.position +
            forward * distanceFromPlayer;

        // Keep the ghost at its original height.
        ghostPosition.y = ghost.transform.position.y;

        ghost.transform.position = ghostPosition;

        // Rotate the ghost toward the player.
        ghost.transform.rotation =
            Quaternion.LookRotation(-forward) *
            Quaternion.Euler(-90f, 0f, 0f);

        // Show the ghost.
        ghost.SetActive(true);

        // Play the sound when the ghost appears.
        if (jumpscareAudio != null)
        {
            jumpscareAudio.Play();
        }

        // Wait before hiding the ghost.
        yield return new WaitForSeconds(ghostDuration);

        // Hide the ghost.
        ghost.SetActive(false);

        // Display the introduction letter.
        ShowLetter();
    }

    public void ShowLetter()
    {
        // Position the letter in front of the player.
        letterCanvas.transform.position =
            playerCamera.position +
            playerCamera.forward * letterDistance;

        // Match the camera's rotation.
        letterCanvas.transform.rotation =
            playerCamera.rotation;

        // Show the letter.
        letterCanvas.SetActive(true);
    }

    public void CloseLetter()
    {
        // Hide the letter.
        letterCanvas.SetActive(false);
    }
}
