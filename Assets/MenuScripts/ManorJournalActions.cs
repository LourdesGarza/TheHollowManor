using UnityEngine;
using UnityEngine.SceneManagement;

public class ManorJournalActions : MonoBehaviour
{
    private bool isLoading;

    public void ReturnToMainMenu()
    {
        LoadScene("MainMenu");
    }

    public void ResetInteraction()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    private void LoadScene(string sceneName)
    {
        if (isLoading)
            return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "Add " + sceneName + " to the Build Profiles Scene List."
            );
            return;
        }

        isLoading = true;
        SceneManager.LoadSceneAsync(sceneName);
    }
}