using System.Collections;
using UnityEngine;
using TMPro;

public class MissionMessage : MonoBehaviour
{
    public static MissionMessage Instance;
    public static bool IsShowing { get; private set; }

    public TMP_Text messageText;
    public GameObject background;
    public FirstPersonController player;   // gèle le joueur pendant l'écran noir
    public float showSeconds = 4f;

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
        SetVisible(true);
        IsShowing = true;
        if (player != null) player.playerCanMove = false;

        yield return new WaitForSeconds(seconds);

        SetVisible(false);
        IsShowing = false;
        if (player != null) player.playerCanMove = true;
    }
}