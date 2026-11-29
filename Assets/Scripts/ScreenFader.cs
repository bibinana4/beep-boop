using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;
    public CanvasGroup fadeGroup;
    public float fadeSeconds = 1f;

    void Awake()
    {
        Instance = this;
        if (fadeGroup != null) fadeGroup.alpha = 0f;
    }

    public IEnumerator FadeToBlack()
    {
        yield return Fade(0f, 1f);
    }

    public IEnumerator FadeFromBlack()
    {
        yield return Fade(1f, 0f);
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < fadeSeconds)
        {
            t += Time.deltaTime;
            fadeGroup.alpha = Mathf.Lerp(from, to, t / fadeSeconds);
            yield return null;
        }
        fadeGroup.alpha = to;
    }
}