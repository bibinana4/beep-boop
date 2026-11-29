using System.Collections;
using UnityEngine;
using TMPro;

public class MissionMessage : MonoBehaviour
{
    public static MissionMessage Instance;
    public static bool IsShowing { get; private set; }

    public TMP_Text messageText;
    public GameObject background;
    public FirstPersonController player;
    public float showSeconds = 4f;
    public float charactersPerSecond = 30f;

    void Awake()
    {
        Instance = this;
        IsShowing = false;
        SetVisible(false);
    }

    void SetVisible(bool visible)
    {
        if (messageText != null) messageText.gameObject.SetActive(visible);
        if (background != null) background.SetActive(visible);
    }

    public void Show(string message)
    {
        Show(message, showSeconds);
    }

    public void Show(string message, float seconds)
    {
        if (messageText == null) return;
        StopAllCoroutines();
        StartCoroutine(ShowRoutine(message, seconds));
    }

    IEnumerator ShowRoutine(string message, float seconds)
    {
        messageText.text = message;
        messageText.maxVisibleCharacters = 0;
        SetVisible(true);
        IsShowing = true;
        if (player != null) player.playerCanMove = false;

        messageText.ForceMeshUpdate();
        int total = messageText.textInfo.characterCount;
        float typingTime = total / charactersPerSecond;
        float visible = 0f;

        while (visible < total)
        {
            visible += charactersPerSecond * Time.deltaTime;
            messageText.maxVisibleCharacters = Mathf.FloorToInt(visible);
            yield return null;
        }
        messageText.maxVisibleCharacters = 99999;

        yield return new WaitForSeconds(Mathf.Max(1.5f, seconds - typingTime));

        SetVisible(false);
        IsShowing = false;
        if (player != null) player.playerCanMove = true;
    }
}