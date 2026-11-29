using System.Collections;
using UnityEngine;

public class SlowWalk : MonoBehaviour
{
    public FirstPersonController player;
    public float targetWalkSpeed = 1.5f;
    public float secondsToSlow = 30f;

    public void BeginSlowDown()
    {
        if (player == null) return;
        player.enableSprint = false;
        StopAllCoroutines();
        StartCoroutine(SlowRoutine());
    }

    private IEnumerator SlowRoutine()
    {
        float startSpeed = player.walkSpeed;
        float t = 0f;

        while (t < secondsToSlow)
        {
            if (!MissionMessage.IsShowing && !DialogueManager.IsOpen)
            {
                t += Time.deltaTime;
            }
            player.walkSpeed = Mathf.Lerp(startSpeed, targetWalkSpeed, t / secondsToSlow);
            yield return null;
        }

        player.walkSpeed = targetWalkSpeed;
    }
}
