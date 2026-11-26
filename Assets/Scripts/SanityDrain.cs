using UnityEngine;

public class SanityDrain : MonoBehaviour
{
    public PlayerSanity playerSanity;   // drag your player here
    public int damageAmount = 1;        // how much sanity to lose each tick
    public float secondsPerTick = 3f;   // how often

    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= secondsPerTick)
        {
            timer -= secondsPerTick;
            playerSanity.TakeDamage(damageAmount);
        }
    }
}