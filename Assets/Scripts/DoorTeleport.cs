using System.Collections;
using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    public Transform destination;
    public FirstPersonController player;
    public float blackSeconds = 0.5f;

    private bool busy = false;

    public void Go()
    {
        if (busy || destination == null || ScreenFader.Instance == null) return;
        StartCoroutine(GoRoutine());
    }

    private IEnumerator GoRoutine()
    {
        busy = true;
        if (player == null) player = FindFirstObjectByType<FirstPersonController>();
        player.playerCanMove = false;

        yield return ScreenFader.Instance.FadeToBlack();

        CharacterController cc = player.GetComponent<CharacterController>();
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (cc != null) cc.enabled = false;

        player.transform.position = destination.position;
        if (rb != null)
        {
            rb.position = destination.position;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        if (cc != null) cc.enabled = true;
        Physics.SyncTransforms();

        yield return new WaitForFixedUpdate();
        yield return new WaitForSeconds(blackSeconds);

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        yield return ScreenFader.Instance.FadeFromBlack();

        player.playerCanMove = true;
        busy = false;
    }
}