using UnityEngine;

public class SprintBoost : MonoBehaviour
{
    public FirstPersonController player;   // glisse FirstPersonController ici
    public float boostAmount = 0.4f;       // gain à chaque interaction
    public float maxSprintSpeed = 7f;      // limite

    public void Boost()
    {
        if (player == null) return;

        if (!player.enableSprint)
        {
            player.enableSprint = true;
            player.sprintSpeed = player.walkSpeed;
        }

        player.sprintSpeed = Mathf.Min(player.sprintSpeed + boostAmount, maxSprintSpeed);
        Debug.Log("Sprint speed: " + player.sprintSpeed);
    }
}