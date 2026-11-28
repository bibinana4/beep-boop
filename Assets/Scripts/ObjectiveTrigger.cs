using UnityEngine;

public class ObjectiveTrigger : MonoBehaviour
{
    public string objectiveID = "go_to_doctor";
    [TextArea]
    public string objectiveDescription = "Go to the doctor's office.";

    public void SetObjective()
    {
        if (ObjectiveManager.Instance == null)
        {
            Debug.LogError("No ObjectiveManager in the scene!");
            return;
        }
        ObjectiveManager.Instance.SetObjective(objectiveID, objectiveDescription);
    }
}