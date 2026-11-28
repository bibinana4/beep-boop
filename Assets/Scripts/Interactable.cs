using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public string promptText = "Press E to interact";
    public bool canInteract = true;
    public UnityEvent onInteract;

    public void Interact()
    {
        if (!canInteract) return;
        Debug.Log("Interacted with " + gameObject.name);
        onInteract.Invoke();
    }

    public void DisableInteraction()
    {
        canInteract = false;
    }

    public void EnableInteraction()
    {
        canInteract = true;
    }
}