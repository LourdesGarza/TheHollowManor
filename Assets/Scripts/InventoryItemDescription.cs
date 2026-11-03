using UnityEngine;

public class InventoryItemDescription : MonoBehaviour
{
    public GameObject itemDescription;

    public void ToggleDescription()
    {
        if (itemDescription != null)
        {
            itemDescription.SetActive(
                !itemDescription.activeSelf
            );
        }
    }
}
