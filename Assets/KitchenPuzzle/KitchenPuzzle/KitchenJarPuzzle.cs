using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class KitchenJarPuzzle : MonoBehaviour
{
    public XRSocketInteractor[] slots;
    public XRGrabInteractable[] correctOrder;
    public GameObject reward;
    public TextMesh clue;
    public UnityEvent onSolved = new UnityEvent();

    private bool solved;

    void Start()
    {
        // Check if the puzzle was already completed
        solved = DoorTrigger.kitchenPuzzleCompleted;

        if (reward)
            reward.SetActive(solved);
    }

    void Update()
    {
        if (solved || slots == null || correctOrder == null ||
            slots.Length != 3 || correctOrder.Length != 3)
            return;

        bool full = true;
        bool correct = true;

        // Check the order of the jars
        for (int i = 0; i < 3; i++)
        {
            if (!slots[i] || !correctOrder[i])
                return;

            var selected = slots[i].interactablesSelected;

            if (selected.Count == 0)
            {
                full = false;
                correct = false;
            }
            else if (selected[0].transform != correctOrder[i].transform)
            {
                correct = false;
            }
        }

        if (clue)
            clue.text = full && !correct
                ? "Wrong order. Try again."
                : "Honey, then jam,\nthen the plain jar.";

        if (!correct)
            return;

        solved = true;

        // Unlock the door to the Yard
        DoorTrigger.kitchenPuzzleCompleted = true;

        if (clue)
            clue.text = "Recipe complete!";

        // Reveal the collectible letter
        if (reward)
            reward.SetActive(true);

        onSolved.Invoke();

        Debug.Log("Kitchen puzzle solved!");
        Debug.Log("Yard door unlocked!");
    }
}