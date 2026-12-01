
using UnityEngine;

public class CollectibleLetter : MonoBehaviour
{
    // Number used to identify the letter.
    [Range(1, 5)]
    public int letterNumber = 1;

    // Reference to the inventory manager.
    public InventoryManager inventoryManager;

    // Reference to the document viewer.
    public InventoryDocumentViewer documentViewer;

    // Sound played when collecting a letter.
    public AudioClip pickupSound;

    // Volume of the collection sound.
    public float pickupVolume = 0.5f;

    void Start()
    {
        // Hide the letter if it was already collected
        // during a previous visit to this room.
        if (inventoryManager != null)
        {
            if (inventoryManager.HasLetter(letterNumber))
            {
                gameObject.SetActive(false);
            }
        }
    }

    public void CollectLetter()
    {
        // Make sure the inventory is assigned.
        if (inventoryManager == null)
        {
            return;
        }

        // Add the letter to the inventory.
        inventoryManager.CollectLetter(letterNumber);

        // Play the letter collection sound.
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(
                pickupSound,
                Camera.main.transform.position,
                pickupVolume
            );
        }

        // Display the letter for the player to read.
        if (documentViewer != null)
        {
            documentViewer.ShowLetter(letterNumber);
        }

        // Remove the physical letter from the room.
        gameObject.SetActive(false);
    }
}
