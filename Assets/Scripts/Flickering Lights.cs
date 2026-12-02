using UnityEngine;
using System.Collections;

public class FlickeringLight : MonoBehaviour
{
    public float minTimeBetweenFlickers = 3f;   // shortest calm period (seconds)
    public float maxTimeBetweenFlickers = 12f;  // longest calm period (seconds)
    public int maxFlickersPerBurst = 4;         // how many blinks in one flicker

    private Light lightSource;
    private Renderer panelRenderer;
    private float baseIntensity;
    private Color baseEmission;

    private void Start()
    {
        lightSource = GetComponentInChildren<Light>();
        panelRenderer = GetComponent<Renderer>();

        if (lightSource != null) baseIntensity = lightSource.intensity;
        if (panelRenderer != null) baseEmission = panelRenderer.material.GetColor("_EmissionColor");

        StartCoroutine(FlickerLoop());
    }

    private IEnumerator FlickerLoop()
    {
        while (true)
        {
            // stay steady for a random while
            yield return new WaitForSeconds(Random.Range(minTimeBetweenFlickers, maxTimeBetweenFlickers));

            // then flicker a few times quickly
            int flickers = Random.Range(1, maxFlickersPerBurst + 1);
            for (int i = 0; i < flickers; i++)
            {
                SetBrightness(Random.Range(0f, 0.4f));
                yield return new WaitForSeconds(Random.Range(0.03f, 0.12f));
                SetBrightness(1f);
                yield return new WaitForSeconds(Random.Range(0.03f, 0.12f));
            }
        }
    }

    private void SetBrightness(float amount)
    {
        if (lightSource != null) lightSource.intensity = baseIntensity * amount;
        if (panelRenderer != null) panelRenderer.material.SetColor("_EmissionColor", baseEmission * amount);
    }
}