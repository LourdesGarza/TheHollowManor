
using UnityEngine;
using HeyHeyThere.PSXMansionKit;

public class SecretDoorUnlock : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public Machine secretDoor;

    private bool isUnlocked = false;

    public void UnlockDoor()
    {
        if (isUnlocked)
        {
            return;
        }

        if (inventoryManager != null && inventoryManager.HasRustyKey())
        {
            isUnlocked = true;
            secretDoor.SetOn(true);

            Debug.Log("Secret Door unlocked!");
        }
        else
        {
            Debug.Log("You need the Rusty Key to unlock this door.");
        }
    }
    

/*void Update()
{
    // Test collecting the key with K
    if (UnityEngine.InputSystem.Keyboard.current != null &&
        UnityEngine.InputSystem.Keyboard.current.kKey.wasPressedThisFrame)
    {
        if (inventoryManager != null)
        {
            inventoryManager.CollectKey();
        }
    }

    // Test unlocking the door with U
    if (UnityEngine.InputSystem.Keyboard.current != null &&
        UnityEngine.InputSystem.Keyboard.current.uKey.wasPressedThisFrame)
    {
        UnlockDoor();
    }
}
*/

}
