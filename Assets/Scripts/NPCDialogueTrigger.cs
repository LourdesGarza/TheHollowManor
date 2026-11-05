
using UnityEngine;

public class NPCDialogueTrigger : MonoBehaviour
{
    public GameObject dialoguePanel;
    public Transform player;
    public float interactionDistance = 3f;

    void Update()
    {
        if (player == null || dialoguePanel == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        dialoguePanel.SetActive(distance <= interactionDistance);
    }
}
