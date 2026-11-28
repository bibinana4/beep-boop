using UnityEngine;

[RequireComponent(typeof(Interactable))]
public class ObjectiveGate : MonoBehaviour
{
    // The objective ID that must be active before this object can be used
    public string requiredObjectiveID = "go_to_doctor";

    private Interactable interactable;

    void Awake()
    {
        interactable = GetComponent<Interactable>();
    }

    void Update()
    {
        if (ObjectiveManager.Instance == null) return;
        interactable.canInteract = ObjectiveManager.Instance.IsCurrent(requiredObjectiveID);
    }
}
