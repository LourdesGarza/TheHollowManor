
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransition : MonoBehaviour
{
    [SerializeField] private string destinationScene = "Library";

    private bool isLoading = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isLoading)
            return;

        // Only respond to the player's collider.
        if (!other.CompareTag("Player"))
            return;

        if (!Application.CanStreamedLevelBeLoaded(destinationScene))
        {
            Debug.LogError("Scene not found: " + destinationScene);
            return;
        }

        isLoading = true;
        SceneManager.LoadSceneAsync(destinationScene);
    }
}
