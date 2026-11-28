using UnityEngine;

public class SanityDrain : MonoBehaviour
{
    public PlayerSanity playerSanity;
    public FirstPersonController player;     // glisse FirstPersonController ici
    public int damageAmount = 1;
    public float slowSecondsPerTick = 4f;    // après la réceptionniste
    public float fastSecondsPerTick = 2f;    // après le docteur
    public float sprintDrainMultiplier = 2f; // x2 quand le joueur sprinte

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

    private bool IsSprinting()
    {
        if (player == null || !player.enableSprint) return false;
        bool moving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
        return moving && Input.GetKey(player.sprintKey);
    }

    private void Update()
    {
        if (!draining) return;
        if (DialogueManager.IsOpen || MissionMessage.IsShowing) return;   // pause pendant dialogues et écran noir

        float speed = IsSprinting() ? sprintDrainMultiplier : 1f;
        timer += Time.deltaTime * speed;

        if (timer >= secondsPerTick)
        {
            timer -= secondsPerTick;
            playerSanity.TakeDamage(damageAmount);
        }
    }
}