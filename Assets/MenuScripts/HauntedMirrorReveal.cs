using System.Collections;
using UnityEngine;

public class HauntedMirrorReveal : MonoBehaviour
{
    [SerializeField] private CanvasGroup mainPanel;
    [SerializeField] private CanvasGroup welcomeText;

    private void Awake()
    {
        if (mainPanel == null || welcomeText == null)
        {
            Debug.LogError("Assign both Canvas Groups on MenuManager.");
            enabled = false;
            return;
        }

        mainPanel.alpha = 0f;
        mainPanel.interactable = false;
        mainPanel.blocksRaycasts = false;

        welcomeText.gameObject.SetActive(true);
        welcomeText.alpha = 0f;
        welcomeText.interactable = false;
        welcomeText.blocksRaycasts = false;
    }

    private IEnumerator Start()
    {
        yield return Fade(welcomeText, 0f, 1f, 1.2f);
        yield return new WaitForSecondsRealtime(1.5f);
        yield return Fade(welcomeText, 1f, 0f, 0.8f);

        welcomeText.gameObject.SetActive(false);

        yield return Fade(mainPanel, 0f, 1f, 1.2f);

        mainPanel.interactable = true;
        mainPanel.blocksRaycasts = true;
    }

    private IEnumerator Fade(
        CanvasGroup group, float from, float to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            group.alpha = Mathf.Lerp(
                from, to, Mathf.SmoothStep(0f, 1f, progress));

            yield return null;
        }

        group.alpha = to;
    }
}