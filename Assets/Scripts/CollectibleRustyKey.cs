
using UnityEngine;

public class CollectibleRustyKey : MonoBehaviour
{
    // Reference to the inventory manager.
    public InventoryManager inventoryManager;

    // Sound played when collecting the key.
    public AudioClip pickupSound;

    // Volume of the collection sound.
    public float pickupVolume = 0.5f;

    void Start()
    {
        // Hide the key if it was already collected.
        if (inventoryManager != null &&
            inventoryManager.HasRustyKey())
        {
            gameObject.SetActive(false);
        }
    }

    public void CollectRustyKey()
    {
        if (inventoryManager != null)
        {
            // Add the rusty key to the inventory.
            inventoryManager.CollectKey();

            // Play the key collection sound.
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    pickupSound,
                    Camera.main != null
                        ? Camera.main.transform.position
                        : transform.position,
                    pickupVolume
                );
            }

            // Remove the physical key.
            gameObject.SetActive(false);
        }
    }
}
