using System;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public static bool IsOpen { get; private set; }

    public GameObject dialoguePanel;
    public TMP_Text dialogueText;
    public float charactersPerSecond = 40f;

    private DialogueLine[] currentLines;
    private int index;
    private Action onFinished;
    private int openedFrame;
    private bool isTyping;
    private float visibleCount;
    private int totalCharacters;

    void Awake()
    {
        Instance = this;
        IsOpen = false;
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    public void StartDialogue(DialogueLine[] lines, Action finishedCallback)
    {
        if (lines == null || lines.Length == 0) return;
        currentLines = lines;
        index = 0;
        onFinished = finishedCallback;
        openedFrame = Time.frameCount;
        IsOpen = true;
        dialoguePanel.SetActive(true);
        ShowLine(0);
    }

    void ShowLine(int i)
    {
        DialogueLine line = currentLines[i];
        string prefix = string.IsNullOrEmpty(line.speaker) ? "" : line.speaker.Trim() + ": ";
        dialogueText.text = prefix + line.text.Trim();
        dialogueText.ForceMeshUpdate();
        totalCharacters = dialogueText.textInfo.characterCount;
        visibleCount = prefix.Length;
        dialogueText.maxVisibleCharacters = prefix.Length;
        isTyping = true;
    }

    void FinishTyping()
    {
        isTyping = false;
        dialogueText.maxVisibleCharacters = 99999;
    }

    void Update()
    {
        if (!IsOpen) return;

        if (isTyping)
        {
            visibleCount += charactersPerSecond * Time.deltaTime;
            dialogueText.maxVisibleCharacters = Mathf.FloorToInt(visibleCount);
            if (visibleCount >= totalCharacters) FinishTyping();
        }

        // Ignore the same E press that opened the dialogue
        if (Input.GetKeyDown(KeyCode.E) && Time.frameCount != openedFrame)
        {
            if (isTyping)
            {
                FinishTyping();
            }
            else
            {
                index++;
                if (index < currentLines.Length) ShowLine(index);
                else Close();
            }
        }
    }

    void Close()
    {
        IsOpen = false;
        isTyping = false;
        dialoguePanel.SetActive(false);
        Action callback = onFinished;
        onFinished = null;
        if (callback != null) callback();
    }
}