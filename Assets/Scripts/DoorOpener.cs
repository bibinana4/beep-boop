using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    [Header("Ouverture")]
    public float openAngle = 90f;               // mets -90 si elle s'ouvre dans le mauvais sens
    public Vector3 axis = new Vector3(0, 1, 0); // essaie (1,0,0) ou (0,0,1) si elle tourne mal
    public float speed = 3f;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen = false;

    void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.AngleAxis(openAngle, axis.normalized);
    }

    void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * speed);
    }

    public void Toggle() { isOpen = !isOpen; }
    public void Open() { isOpen = true; }
    public void Close() { isOpen = false; }
}