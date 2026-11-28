using UnityEngine;

public class MissionMessageTrigger : MonoBehaviour
{
    [TextArea]
    public string message = "Mission terminée !";

    public void ShowMessage()
    {
        if (MissionMessage.Instance == null)
        {
            Debug.LogError("No MissionMessage in the scene!");
            return;
        }
        MissionMessage.Instance.Show(message);
    }
}