
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryController : MonoBehaviour
{
    public GameObject inventoryPanel;
    public GameObject documentViewer;
    public InputActionReference toggleInventoryAction;

    void OnEnable()
    {
        if (toggleInventoryAction != null)
        {
            toggleInventoryAction.action.Enable();
            toggleInventoryAction.action.performed += OnInventoryPressed;
        }
    }

    void Start()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    void Update()
    {
        // Keep the I key for testing without the headset
        if (Keyboard.current != null &&
            Keyboard.current.iKey.wasPressedThisFrame)
        {
            ToggleInventory();
        }
    }

    void OnInventoryPressed(InputAction.CallbackContext context)
    {
        ToggleInventory();
    }

    public void ToggleInventory()
    {
        // Close the document if the player is reading one.
        if (documentViewer != null &&
            documentViewer.activeSelf)
        {
            documentViewer.SetActive(false);
            inventoryPanel.SetActive(false);
            return;
        }

        // Open or close the inventory normally.
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }
    }

    void OnDisable()
    {
        if (toggleInventoryAction != null)
        {
            toggleInventoryAction.action.performed -= OnInventoryPressed;
            toggleInventoryAction.action.Disable();
        }
    }
}
