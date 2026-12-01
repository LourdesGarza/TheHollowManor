
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    // Original rusty key UI.
    public GameObject keyLabel;
    public GameObject keyIcon;
    public Button keyButton;
    public GameObject itemDescription;

    // Kitchen key UI.
    public GameObject kitchenKeyIcon;
    public Button kitchenKeyButton;

    // Buttons for the five collectible letters.
    public Button[] letterButtons = new Button[5];

    // Static variables keep collected items
    // when changing between scenes.
    private static bool hasRustyKey = false;
    private static bool hasKitchenKey = false;

    // Each position represents one of the five letters.
    private static bool[] collectedLetters = new bool[5];

    void Start()
    {
        RefreshInventory();

        if (itemDescription != null)
        {
            itemDescription.SetActive(false);
        }
    }

// Temporary keyboard shortcuts for testing.
void Update()
{
    if (UnityEngine.InputSystem.Keyboard.current != null)
    {
        // Press K to collect the kitchen key.
        if (UnityEngine.InputSystem.Keyboard.current.kKey.wasPressedThisFrame)
        {
            CollectKitchenKey();
        }

        // Press R to collect the rusty key.
        if (UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame)
        {
            CollectKey();
        }

        // Press P to complete the kitchen puzzle.
        if (UnityEngine.InputSystem.Keyboard.current.pKey.wasPressedThisFrame)
        {
            DoorTrigger.kitchenPuzzleCompleted = true;
        }

        // Press T to collect the first four letters.
if (UnityEngine.InputSystem.Keyboard.current.tKey.wasPressedThisFrame)
{
    CollectLetter(1);
    CollectLetter(2);
    CollectLetter(3);
    CollectLetter(4);
}

// Press Y to collect the final letter.
if (UnityEngine.InputSystem.Keyboard.current.yKey.wasPressedThisFrame)
{
    CollectLetter(5);
}
    }
}

    // Updates the inventory based on collected items.
    public void RefreshInventory()
    {
        if (keyLabel != null)
            keyLabel.SetActive(hasRustyKey);

        if (keyIcon != null)
            keyIcon.SetActive(hasRustyKey);

        if (keyButton != null)
            keyButton.interactable = hasRustyKey;

        if (kitchenKeyIcon != null)
            kitchenKeyIcon.SetActive(hasKitchenKey);

        if (kitchenKeyButton != null)
            kitchenKeyButton.interactable = hasKitchenKey;

        // Update each letter button.
        for (int i = 0; i < letterButtons.Length &&
             i < collectedLetters.Length; i++)
        {
            if (letterButtons[i] != null)
            {
                letterButtons[i].interactable =
                    collectedLetters[i];
            }
        }
    }

    // Collect the rusty key from the well.
    public void CollectKey()
    {
        hasRustyKey = true;

        RefreshInventory();

        Debug.Log("Rusty Key added to inventory!");
    }

    // Check if the player has the rusty key.
    public bool HasRustyKey()
    {
        return hasRustyKey;
    }

    // Collect the kitchen key from the bedroom.
    public void CollectKitchenKey()
    {
        hasKitchenKey = true;

        RefreshInventory();

        Debug.Log("Kitchen Key added to inventory!");
    }

    // Check if the player has the kitchen key.
    public bool HasKitchenKey()
    {
        return hasKitchenKey;
    }

    // Add a letter to the player's inventory.
    public void CollectLetter(int letterNumber)
    {
        int index = letterNumber - 1;

        if (index >= 0 && index < collectedLetters.Length)
        {
            collectedLetters[index] = true;

            RefreshInventory();

            Debug.Log("Letter " + letterNumber +
                      " added to inventory!");
        }
    }

    // Check if a specific letter has been collected.
    public bool HasLetter(int letterNumber)
    {
        int index = letterNumber - 1;

        if (index >= 0 && index < collectedLetters.Length)
        {
            return collectedLetters[index];
        }

        return false;
    }

    // Count how many letters the player has collected.
    public int GetLetterCount()
    {
        int count = 0;

        foreach (bool collected in collectedLetters)
        {
            if (collected)
            {
                count++;
            }
        }

        return count;
    }

    // Check if the player can enter the End Room.
    public bool HasAllLetters()
    {
        return GetLetterCount() == 5;
    }

    // Reset the inventory when starting a new game.
    public static void ResetInventory()
    {
        hasRustyKey = false;
        hasKitchenKey = false;
        collectedLetters = new bool[5];
    }
}
