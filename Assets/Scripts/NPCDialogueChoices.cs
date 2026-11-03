
using UnityEngine;
using TMPro;

public class NPCDialogueChoices : MonoBehaviour
{
    public TMP_Text dialogueText;
    public GameObject responseButton1;
    public GameObject responseButton2;

    public void ChooseResponse1()
    {
        dialogueText.text =
            "The others used to play with me. Now they just sit there and watch.";

        responseButton1.SetActive(false);
        responseButton2.SetActive(false);
    }

    public void ChooseResponse2()
    {
        dialogueText.text =
            "That's what the last person said...";

        responseButton1.SetActive(false);
        responseButton2.SetActive(false);
    }
}
