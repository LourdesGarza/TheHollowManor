
using UnityEngine;
using TMPro;

public class NPCDialogueController : MonoBehaviour
{
    // The entire dialogue panel.
    [SerializeField] private GameObject dialoguePanel;

    // The text where the ghost's dialogue appears.
    [SerializeField] private TMP_Text dialogueText;

    // The question buttons.
    [SerializeField] private GameObject questionButtons;

    void Start()
    {
        // Hide the dialogue when the scene starts.
        dialoguePanel.SetActive(false);
    }

    // Called when the player interacts with the ghost.
    public void OpenDialogue()
    {
        dialoguePanel.SetActive(true);

        dialogueText.text =
            "You should not have come here... " +
            "This mansion holds secrets that were never meant to be found.";

        questionButtons.SetActive(true);
    }

    // Question 1
    public void WhoAreYou()
    {
        dialogueText.text =
            "I once lived in this mansion. " +
            "Now I am trapped here, waiting for someone to uncover the truth.";
    }

    // Question 2
    public void WhatHappened()
    {
        dialogueText.text =
            "A young woman disappeared many years ago. " +
            "Her family claimed she ran away, but I know they were hiding something.";
    }

    // Question 3
    public void HowToEscape()
    {
        dialogueText.text =
            "Find the letters hidden throughout the mansion. " +
            "The first one is somewhere in this room. " +
            "Only the truth will lead you to freedom.";
    }

    // Close the conversation.
    public void CloseDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}
