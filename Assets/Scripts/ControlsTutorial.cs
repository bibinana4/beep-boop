using System.Collections;
using UnityEngine;

public class ControlsTutorial : MonoBehaviour
{
    public GameObject controlsImage;
    public float showSeconds = 8f;
    public float fadeOutSeconds = 1f;

    void Start()
    {
        StartCoroutine(Routine());
    }

    private IEnumerator Routine()
    {
        CanvasGroup group = null;
        if (controlsImage != null)
        {
            group = controlsImage.GetComponent<CanvasGroup>();
            if (group == null) group = controlsImage.AddComponent<CanvasGroup>();
            group.alpha = 1f;
            controlsImage.SetActive(true);
        }

        yield return new WaitForSeconds(showSeconds);

        if (group != null)
        {
            float t = 0f;
            while (t < fadeOutSeconds)
            {
                t += Time.deltaTime;
                group.alpha = Mathf.Lerp(1f, 0f, t / fadeOutSeconds);
                yield return null;
            }
            group.alpha = 0f;
        }

        if (controlsImage != null) controlsImage.SetActive(false);
    }
}