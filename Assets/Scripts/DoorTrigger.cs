
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DoorTrigger : MonoBehaviour
{
    // Scene that the door leads to.
    [SerializeField] private string sceneToLoad = "Library";

    // Player spawn position in the next scene.
    [SerializeField] private Vector3 spawnPosition =
        new Vector3(-0.11f, 1f, -0.315f);

    public enum DoorRequirement
    {
        None,
        KitchenKey,
        RustyKey,
        KitchenPuzzleCompleted,
        AllLettersCollected
    }

    [SerializeField] private DoorRequirement doorRequirement =
        DoorRequirement.None;

    [SerializeField] private InventoryManager inventoryManager;

    public static bool kitchenPuzzleCompleted = false;

    private bool isLoading = false;

    // NEW: Locked-door message UI.
    public GameObject doorMessageCanvas;
    public TMP_Text doorMessage;
    public float messageDuration = 3f;

    // NEW: Door sound effects.
    public AudioSource doorAudioSource;
    public AudioClip lockedSound;
    public AudioClip unlockSound;
    public AudioClip openSound;

    // Keeps track of the message timer.
    private Coroutine messageCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        // Only allow the player to activate the trigger.
        if (!other.CompareTag("Player"))
            return;

        // Prevent duplicate transitions.
        if (isLoading)
            return;

        // Check if the player can enter.
        if (!CanEnterDoor())
            return;

        // Check that the destination scene exists.
        if (!Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.LogError("Scene not found: " + sceneToLoad);
            return;
        }

        isLoading = true;

        // Play the door sounds before changing scenes.
        StartCoroutine(OpenDoor());
    }

    private bool CanEnterDoor()
    {
        switch (doorRequirement)
        {
            case DoorRequirement.None:
                return true;

            case DoorRequirement.KitchenKey:

                if (inventoryManager != null &&
                    inventoryManager.HasKitchenKey())
                {
                    return true;
                }

                ShowLockedMessage(
                    "The door is locked.\n" +
                    "You need the kitchen key.");

                return false;

            case DoorRequirement.RustyKey:

                if (inventoryManager != null &&
                    inventoryManager.HasRustyKey())
                {
                    return true;
                }

                ShowLockedMessage(
                    "The door is locked.\n" +
                    "You need the rusty key.");

                return false;

            case DoorRequirement.KitchenPuzzleCompleted:

                if (kitchenPuzzleCompleted)
                {
                    return true;
                }

                ShowLockedMessage(
                    "Something in the kitchen " +
                    "must be solved first.");

                return false;

            case DoorRequirement.AllLettersCollected:

                if (inventoryManager != null &&
                    inventoryManager.HasAllLetters())
                {
                    return true;
                }

                ShowLockedMessage(
                    "The truth remains incomplete.\n" +
                    "Collect all five letters.");

                return false;

            default:
                return false;
        }
    }

    // Display the locked-door message.
    private void ShowLockedMessage(string message)
    {
        Debug.Log(message);

        // Play the locked-door sound.
        if (doorAudioSource != null && lockedSound != null)
        {
            doorAudioSource.PlayOneShot(lockedSound);
        }

        // Display the message on the player's canvas.
        if (doorMessageCanvas != null && doorMessage != null)
        {
            doorMessage.text = message;
            doorMessageCanvas.SetActive(true);

            // Restart the timer if this door is triggered again.
            if (messageCoroutine != null)
            {
                StopCoroutine(messageCoroutine);
            }

            messageCoroutine = StartCoroutine(HideMessage(message));
        }
    }

    // Hide the message after a few seconds.
    private IEnumerator HideMessage(string displayedMessage)
    {
        yield return new WaitForSeconds(messageDuration);

        // Avoid hiding a different door's newer message.
        if (doorMessage.text == displayedMessage)
        {
            doorMessageCanvas.SetActive(false);
        }

        messageCoroutine = null;
    }

    // Play sounds and transition to the next scene.
    private IEnumerator OpenDoor()
    {
        // Play the unlocking sound for locked doors.
        if (doorRequirement != DoorRequirement.None &&
            doorAudioSource != null && unlockSound != null)
        {
            doorAudioSource.PlayOneShot(unlockSound);

            yield return new WaitForSeconds(unlockSound.length);
        }

        // Play the door-opening sound.
        if (doorAudioSource != null && openSound != null)
        {
            doorAudioSource.PlayOneShot(openSound);

            yield return new WaitForSeconds(openSound.length);
        }

        // Save the player's spawn position.
        PlayerPrefs.SetFloat("SpawnX", spawnPosition.x);
        PlayerPrefs.SetFloat("SpawnY", spawnPosition.y);
        PlayerPrefs.SetFloat("SpawnZ", spawnPosition.z);
        PlayerPrefs.SetInt("UseSpawnPosition", 1);
        PlayerPrefs.Save();

        // Load the destination scene.
        SceneManager.LoadScene(sceneToLoad);
    }
}
