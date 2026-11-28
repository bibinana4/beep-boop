using System;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public static bool IsOpen { get; private set; }

    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    private string[] currentLines;
    private int index;
    private Action onFinished;
    private int openedFrame;

    void Awake()
    {
        Instance = this;
        IsOpen = false;
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    public void StartDialogue(string[] lines, Action finishedCallback)
    {
        if (lines == null || lines.Length == 0) return;
        currentLines = lines;
        index = 0;
        onFinished = finishedCallback;
        openedFrame = Time.frameCount;
        IsOpen = true;
        dialoguePanel.SetActive(true);
        dialogueText.text = currentLines[0];
    }

    void Update()
    {
        // Ignore the same E press that opened the dialogue
        if (IsOpen && Input.GetKeyDown(KeyCode.E) && Time.frameCount != openedFrame)
        {
            index++;
            if (index < currentLines.Length)
            {
                dialogueText.text = currentLines[index];
            }
            else
            {
                Close();
            }
        }
    }

    void Close()
    {
        IsOpen = false;
        dialoguePanel.SetActive(false);
        Action callback = onFinished;
        onFinished = null;
        if (callback != null) callback();
    }
}