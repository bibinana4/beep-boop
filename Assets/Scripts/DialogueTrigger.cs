using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea(2, 5)]
    public string text;
}

public class DialogueTrigger : MonoBehaviour
{
    public DialogueLine[] lines;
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