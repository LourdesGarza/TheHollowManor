
using UnityEngine;

public class HallwayTeleporter : MonoBehaviour
{
    [Header("Teleport Destination")]
    [Tooltip("Where the player will appear.")]
    public Transform destination;

    [Header("Interaction")]
    public KeyCode interactionKey = KeyCode.E;

    [Tooltip("How close the player must be to interact.")]
    public float interactionDistance = 3f;

    [Header("Teleport Settings")]
    [Tooltip("Prevents immediate repeated teleportation.")]
    public float teleportCooldown = 0.5f;

    private Transform player;
    private float nextTeleportTime = 0f;

    void Update()
    {
        if (player == null)
            return;

        // Check whether the player is close enough.
        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance <= interactionDistance &&
            Input.GetKeyDown(interactionKey))
        {
            TeleportPlayer();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;
        }
    }

    void TeleportPlayer()
    {
        if (destination == null)
        {
            Debug.LogWarning(
                "No teleport destination assigned!", this
            );
            return;
        }

        if (Time.time < nextTeleportTime)
            return;

        // Get the player's CharacterController, if present.
        CharacterController controller =
            player.GetComponent<CharacterController>();

        // Disable it temporarily to avoid movement conflicts.
        if (controller != null)
            controller.enabled = false;

        // Move the player to the destination.
        player.position = destination.position;

        // Rotate the player to match the destination.
        player.rotation = destination.rotation;

        // Re-enable the CharacterController.
        if (controller != null)
            controller.enabled = true;

        nextTeleportTime = Time.time + teleportCooldown;

        Debug.Log("Player teleported!");
    }
}