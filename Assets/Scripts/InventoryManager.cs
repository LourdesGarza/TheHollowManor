
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public GameObject keyLabel;
    public GameObject keyIcon;
    public Button keyButton;
    public GameObject itemDescription;

    private bool hasRustyKey = false;

    void Start()
    {
        if (keyLabel != null)
            keyLabel.SetActive(false);

        if (keyIcon != null)
            keyIcon.SetActive(false);

        if (keyButton != null)
            keyButton.interactable = false;

        if (itemDescription != null)
            itemDescription.SetActive(false);
    }

    public void CollectKey()
    {
        hasRustyKey = true;

        if (keyLabel != null)
            keyLabel.SetActive(true);

        if (keyIcon != null)
            keyIcon.SetActive(true);

        if (keyButton != null)
            keyButton.interactable = true;

        Debug.Log("Rusty Key added to inventory!");
    }

    public bool HasRustyKey()
    {
        return hasRustyKey;
    }
}
