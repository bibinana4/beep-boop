using System;
using UnityEngine;
using TMPro;

public class PlayerInteractor : MonoBehaviour
{
    public TMP_Text promptText;
    public float interactDistance = 3f;
    public KeyCode interactKey = KeyCode.E;
    public Camera playerCamera;

    private string lastHitName = "";

    void Start()
    {
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>(true);
        if (playerCamera == null) playerCamera = Camera.main;
        if (playerCamera == null) Debug.LogError("PlayerInteractor: no camera found!");
        HidePrompt();
    }

    void Update()
    {
        if (playerCamera == null) return;

        if (DialogueManager.IsOpen)
        {
            HidePrompt();
            return;
        }

        Interactable target = FindInteractable();

        if (target != null && target.canInteract)
        {
            ShowPrompt(target.promptText);
            if (Input.GetKeyDown(interactKey)) target.Interact();
        }
        else
        {
            HidePrompt();
        }
    }

    Interactable FindInteractable()
    {
        Transform cam = playerCamera.transform;
        RaycastHit[] hits = Physics.RaycastAll(cam.position, cam.forward, interactDistance, ~0, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform)) continue;

            string hitName = hit.collider.gameObject.name;
            if (hitName != lastHitName)
            {
                lastHitName = hitName;
                Interactable found = hit.collider.GetComponentInParent<Interactable>();
                Debug.Log("Ray hits: " + hitName + " | interactable: " + (found != null ? found.name + " canInteract=" + found.canInteract : "none"));
            }
            return hit.collider.GetComponentInParent<Interactable>();
        }

        lastHitName = "";
        return null;
    }

    void ShowPrompt(string message)
    {
        if (promptText == null) return;
        promptText.text = message;
        promptText.gameObject.SetActive(true);
    }

    void HidePrompt()
    {
        if (promptText != null) promptText.gameObject.SetActive(false);
    }
}