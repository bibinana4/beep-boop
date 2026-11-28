using UnityEngine;

public class SanityDrain : MonoBehaviour
{
    public PlayerSanity playerSanity;
    public int damageAmount = 1;
    public float slowSecondsPerTick = 4f;   // après la réceptionniste
    public float fastSecondsPerTick = 2f;   // après le docteur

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

    public void StopDrain()
    {
        draining = false;
    }

    private void Update()
    {
        if (!draining) return;

        timer += Time.deltaTime;
        if (timer >= secondsPerTick)
        {
            timer -= secondsPerTick;
            playerSanity.TakeDamage(damageAmount);
        }
    }
}