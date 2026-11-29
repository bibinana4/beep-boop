using UnityEngine;
using TMPro;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance;
    public TMP_Text objectiveText;
    public string currentObjectiveID = "";

    [Header("Objectif de départ")]
    public string startObjectiveID = "talk_receptionist";
    public string startObjectiveText = "Va parler à la réceptionniste.";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (startObjectiveText != "")
            SetObjective(startObjectiveID, startObjectiveText);
    }

    public void SetObjective(string id, string description)
    {
        currentObjectiveID = id;
        if (objectiveText != null) objectiveText.text = "Objectif: " + description;
        Debug.Log("Objective set -> ID: [" + id + "]  Text: " + description);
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