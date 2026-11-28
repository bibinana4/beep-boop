using UnityEngine;
using TMPro;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance;

    public TMP_Text objectiveText;
    public string currentObjectiveID = "";

    void Awake()
    {
        Instance = this;
        if (objectiveText != null) objectiveText.text = "";
    }

    // Sets a new objective. The ID is a short name the game uses to check order.
    public void SetObjective(string id, string description)
    {
        currentObjectiveID = id;
        if (objectiveText != null) objectiveText.text = "Objective: " + description;
        Debug.Log("New objective [" + id + "]: " + description);
    }

    public bool IsCurrent(string id)
    {
        return currentObjectiveID == id;
    }

    public void ClearObjective()
    {
        currentObjectiveID = "";
        if (objectiveText != null) objectiveText.text = "";
    }
}