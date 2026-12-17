using UnityEngine;

public class CollectibleKitchenKey : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public AudioClip pickupSound;
    public float pickupVolume = 0.5f;

    void Start()
    {
        // Hide the key if it was already collected
        if (inventoryManager != null && inventoryManager.HasKitchenKey())
        {
            gameObject.SetActive(false);
        }
    }

    public void CollectKitchenKey()
    {
        if (inventoryManager == null)
            return;

        // Add the Kitchen Key to the inventory
        inventoryManager.CollectKitchenKey();

        // Play the key pickup sound
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(
                pickupSound, transform.position, pickupVolume);
        }

        // Hide the collected key
        gameObject.SetActive(false);
    }
}