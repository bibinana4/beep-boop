using System.Collections;
using UnityEngine;

public class SanityDrain : MonoBehaviour
{
    public PlayerSanity playerSanity;
    public FirstPersonController player;

    public int damageAmount = 1;
    public float slowSecondsPerTick = 4f;
    public float fastSecondsPerTick = 2f;
    public float veryFastSecondsPerTick = 1f;
    public float sprintDrainMultiplier = 2f;

    private float secondsPerTick;
    private bool draining = false;
    private float timer = 0f;

    public void StartSlowDrain()
    {
        secondsPerTick = slowSecondsPerTick;
        draining = true;
        timer = 0f;
    }

    public void StartFastDrain()
    {
        secondsPerTick = fastSecondsPerTick;
        draining = true;
    }

    public void StartVeryFastDrain()
    {
        secondsPerTick = veryFastSecondsPerTick;
        draining = true;
    }

    public void StartFinalDrain()
    {
        draining = false;
        StopAllCoroutines();
        StartCoroutine(FinalRoutine());
    }

    private IEnumerator FinalRoutine()
    {
        yield return null;
        while (MissionMessage.IsShowing) yield return null;
        yield return new WaitForSeconds(0.5f);
        KillPlayer();
    }

    private void KillPlayer()
    {
        playerSanity.TakeDamage(1000);
    }

    public void StopDrain()
    {
        draining = false;
    }

    private bool IsSprinting()
    {
        if (player == null || !player.enableSprint) return false;
        bool moving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f
                   || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
        return moving && Input.GetKey(player.sprintKey);
    }

    private void Update()
    {
        if (!draining) return;
        if (DialogueManager.IsOpen || MissionMessage.IsShowing) return;

        float speed = IsSprinting() ? sprintDrainMultiplier : 1f;
        timer += Time.deltaTime * speed;

        if (timer >= secondsPerTick)
        {
            timer -= secondsPerTick;
            playerSanity.TakeDamage(damageAmount);
        }
    }
}