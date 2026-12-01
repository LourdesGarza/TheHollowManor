
using UnityEngine;
using UnityEngine.UI;

public class InventoryDocumentViewer : MonoBehaviour
{
    // Inventory containing all the buttons.
    public GameObject inventoryPanel;

    // Panel used to display letters and the map.
    public GameObject documentViewer;

    // Image that displays the selected document.
    public Image documentImage;

    // Reference to the inventory manager.
    public InventoryManager inventoryManager;

    // Images of the five collectible letters.
    public Sprite[] letterImages = new Sprite[5];

    // Image of the mansion map.
    public Sprite mapImage;

    void Start()
    {
        // Hide the viewer when the game starts.
        documentViewer.SetActive(false);
    }

    // Open a letter if the player has collected it.
    public void ShowLetter(int letterNumber)
    {
        int index = letterNumber - 1;

        if (index >= 0 && index < letterImages.Length)
        {
            if (inventoryManager.HasLetter(letterNumber))
            {
                ShowDocument(letterImages[index]);
            }
        }
    }

    // The map is always available.
    public void ShowMap()
    {
        ShowDocument(mapImage);
    }

    // Display the selected image.
    private void ShowDocument(Sprite selectedImage)
    {
        if (selectedImage != null)
        {
            documentImage.sprite = selectedImage;

            inventoryPanel.SetActive(false);
            documentViewer.SetActive(true);
        }
    }

    // Close the document and return to inventory.
    public void CloseDocument()
    {
        documentViewer.SetActive(false);
        inventoryPanel.SetActive(true);
    }
}
