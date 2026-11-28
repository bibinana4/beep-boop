using UnityEngine;

public class MissionMessageTrigger : MonoBehaviour
{
    [TextArea(3, 8)]
    public string message = "Mission terminée !";
    public float seconds = 4f;

    public void ShowMessage()
    {
        if (MissionMessage.Instance == null)
        {
            Debug.LogError("No MissionMessage in the scene!");
            return;
        }
        MissionMessage.Instance.Show(message, seconds);
    }
}