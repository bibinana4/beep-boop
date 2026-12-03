using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class ZoneEvent : MonoBehaviour
{
    [Header("Quand le joueur touche la zone ou le mur")]
    public UnityEvent onPlayerEnter;

    [Header("Délai avant de pouvoir recommencer (secondes)")]
    public float cooldownSeconds = 4f;

    private float nextAllowedTime = 0f;

    // Si le collider est en "Is Trigger" (zone traversable)
    void OnTriggerEnter(Collider other)
    {
        Handle(other);
    }

    // Si le collider est solide (mur invisible)
    void OnCollisionEnter(Collision collision)
    {
        Handle(collision.collider);
    }

    void Handle(Collider other)
    {
        if (Time.time < nextAllowedTime) return;
        if (other.GetComponentInParent<FirstPersonController>() == null) return;

        nextAllowedTime = Time.time + cooldownSeconds;
        onPlayerEnter.Invoke();
    }
}