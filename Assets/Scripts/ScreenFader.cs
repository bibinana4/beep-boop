using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;
    public CanvasGroup fadeGroup;
    public float fadeSeconds = 1f;

    [Header("Au demarrage de la scene")]
    public bool fadeInOnStart = true;
    public float startDelay = 0.4f;
    public float startFadeSeconds = 2.5f;

    void Awake()
    {
        Instance = this;
        if (fadeGroup != null) fadeGroup.alpha = fadeInOnStart ? 1f : 0f;
    }

    void Start()
    {
        if (fadeInOnStart) StartCoroutine(StartRoutine());
    }

    private IEnumerator StartRoutine()
    {
        yield return new WaitForSeconds(startDelay);
        yield return Fade(1f, 0f, startFadeSeconds);
    }

    public IEnumerator FadeToBlack()
    {
        yield return Fade(0f, 1f, fadeSeconds);
    }

    public IEnumerator FadeFromBlack()
    {
        yield return Fade(1f, 0f, fadeSeconds);
    }

    private IEnumerator Fade(float from, float to, float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            t += Time.deltaTime;
            fadeGroup.alpha = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }
        fadeGroup.alpha = to;
    }
}