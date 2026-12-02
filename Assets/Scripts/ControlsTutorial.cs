using System.Collections;
using UnityEngine;

public class ControlsTutorial : MonoBehaviour
{
    public GameObject controlsImage;
    public FirstPersonController player;
    public float showSeconds = 8f;

    void Start()
    {
        StartCoroutine(Routine());
    }

    private IEnumerator Routine()
    {
        if (controlsImage != null) controlsImage.SetActive(true);
        if (player != null) player.playerCanMove = false;

        yield return new WaitForSeconds(showSeconds);

        if (controlsImage != null) controlsImage.SetActive(false);
        if (player != null) player.playerCanMove = true;
    }
}