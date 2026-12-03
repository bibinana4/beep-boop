using UnityEngine;

public class IdleSway : MonoBehaviour
{
    [Header("Respiration (monte/descend)")]
    public float breatheHeight = 0.01f;
    public float breatheSpeed = 1.2f;

    [Header("Balancement (tourne un peu)")]
    public float swayAngle = 1.5f;
    public float swaySpeed = 0.6f;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private float offset;

    void Start()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
        offset = Random.value * 10f; // chaque personnage a son propre rythme
    }

    void Update()
    {
        float t = Time.time + offset;

        float y = Mathf.Sin(t * breatheSpeed) * breatheHeight;
        transform.localPosition = startPosition + new Vector3(0f, y, 0f);

        float angle = Mathf.Sin(t * swaySpeed) * swayAngle;
        transform.localRotation = startRotation * Quaternion.Euler(0f, angle, 0f);
    }
}