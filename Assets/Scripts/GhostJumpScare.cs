
using System.Collections;
using UnityEngine;

public class GhostJumpScare : MonoBehaviour
{
    // The ghost that appears during the jumpscare.
    public GameObject ghost;

    // Audio source used for the jumpscare sound.
    public AudioSource jumpscareAudio;

    // The player's VR camera.
    public Transform playerCamera;

    // Distance between the player and the ghost.
    public float distanceFromPlayer = 1.5f;

    // How long the ghost stays visible.
    public float ghostDuration = 2f;

    // Makes sure the jumpscare only happens once.
    private bool hasTriggered = false;

    void Start()
    {
        // Hide the ghost at the start.
        if (ghost != null)
        {
            ghost.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the player entered the trigger.
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            // Start the jumpscare.
            StartCoroutine(PlayJumpScare());
        }
    }

    IEnumerator PlayJumpScare()
    {
        if (ghost != null && playerCamera != null)
        {
            // Get the direction the player is looking.
            Vector3 forward = playerCamera.forward;

            // Keep the ghost at the player's floor level.
            forward.y = 0f;
            forward.Normalize();

            // Place the ghost in front of the player.
            Vector3 ghostPosition =
                playerCamera.position +
                forward * distanceFromPlayer;

            // Keep the ghost's original height.
            ghostPosition.y = ghost.transform.position.y;

            ghost.transform.position = ghostPosition;

            // Rotate the ghost to face the player.
            // Keep the model's original X rotation.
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
        }

        Debug.Log("Ghost jumpscare started!");

        // Wait before hiding the ghost.
        yield return new WaitForSeconds(ghostDuration);

        if (ghost != null)
        {
            ghost.SetActive(false);
        }

        Debug.Log("Ghost jumpscare finished!");
    }
}
