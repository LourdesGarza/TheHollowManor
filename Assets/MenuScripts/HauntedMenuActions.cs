using UnityEngine;
using UnityEngine.SceneManagement;

public class HauntedMenuActions : MonoBehaviour
{
    [SerializeField] private string gameplayScene = "Prototype";

    private bool isLoading;

    public void EnterManor()
    {
        if (isLoading)
            return;

        if (!Application.CanStreamedLevelBeLoaded(gameplayScene))
        {
            Debug.LogError("Add " + gameplayScene + " to the Build Profiles Scene List.");
            return;
        }

        isLoading = true;
        SceneManager.LoadSceneAsync(gameplayScene);
    }

    public void LeaveManor()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}