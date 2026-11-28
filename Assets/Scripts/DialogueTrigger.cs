using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger : MonoBehaviour
{
    [TextArea(2, 5)]
    public string[] lines;
    public UnityEvent onDialogueFinished;

    public void StartDialogue()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("No DialogueManager in the scene!");
            return;
        }
        DialogueManager.Instance.StartDialogue(lines, () => onDialogueFinished.Invoke());
    }
}