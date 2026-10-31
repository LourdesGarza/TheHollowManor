using UnityEngine;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public GameObject keyLabel;

    public void CollectKey()
    {
        keyLabel.SetActive(true);
        Debug.Log("Rusty Key added to inventory!");
    }
}
