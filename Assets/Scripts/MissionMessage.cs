using System.Collections;
using UnityEngine;
using TMPro;

public class MissionMessage : MonoBehaviour
{
    public static MissionMessage Instance;

    public TMP_Text messageText;
    public GameObject background;
    public float showSeconds = 4f;

    void Awake()
    {
        Instance = this;
        SetVisible(false);
    }

    void SetVisible(bool visible)
    {
        if (messageText != null) messageText.gameObject.SetActive(visible);
        if (background != null) background.SetActive(visible);
    }

    public void Show(string message)
    {
        if (messageText == null) return;
        StopAllCoroutines();
        StartCoroutine(ShowRoutine(message));
    }

    IEnumerator ShowRoutine(string message)
    {
        messageText.text = message;
        SetVisible(true);
        yield return new WaitForSeconds(showSeconds);
        SetVisible(false);
    }
}