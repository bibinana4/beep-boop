using UnityEngine;

public class HeldItemManager : MonoBehaviour
{
    public static HeldItemManager Instance;
    public static string CurrentID = "";

    [Header("Balancement (en pixels)")]
    public float bobSpeed = 9f;
    public float bobAmount = 14f;
    public float idleSpeed = 1.2f;
    public float idleAmount = 4f;
    public float pixelStep = 4f;

    [Header("Apparition")]
    public float hiddenDrop = 600f;
    public float raiseSpeed = 1100f;

    [Header("Test (clic droit sur le composant)")]
    public string testID = "Pills";

    private RectTransform rect;
    private Vector2 basePos;
    private float drop;
    private bool holding = false;
    private GameObject current;
    private float bobTimer;
    private float moveAmount;

    void Awake()
    {
        Instance = this;
        rect = GetComponent<RectTransform>();
        basePos = rect.anchoredPosition;
        drop = hiddenDrop;
        HideAll();
    }

    void HideAll()
    {
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        current = null;
        CurrentID = "";
    }

    // Le nom de l'objet enfant = l'identifiant (ex: "Pills", "Folder")
    public void Hold(string id)
    {
        Transform found = transform.Find(id);
        if (found == null)
        {
            Debug.LogWarning("HeldItemManager: aucun enfant nomme [" + id + "]");
            return;
        }
        foreach (Transform child in transform) child.gameObject.SetActive(child == found);
        current = found.gameObject;
        CurrentID = id;
        holding = true;
        Debug.Log("Objet tenu: " + id);
    }

    public void Clear()
    {
        holding = false;
    }

    [ContextMenu("Test Hold")]
    void TestHold() { Hold(testID); }

    [ContextMenu("Test Clear")]
    void TestClear() { Clear(); }

    void Update()
    {
        float target = holding ? 0f : hiddenDrop;
        drop = Mathf.MoveTowards(drop, target, Time.deltaTime * raiseSpeed);

        if (!holding && drop >= hiddenDrop - 0.5f && current != null)
        {
            current.SetActive(false);
            current = null;
            CurrentID = "";
        }

        bool moving = !DialogueManager.IsOpen &&
            (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f ||
             Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f);

        moveAmount = Mathf.MoveTowards(moveAmount, moving ? 1f : 0f, Time.deltaTime * 4f);
        bobTimer += Time.deltaTime * (moving ? bobSpeed : idleSpeed);

        float bobX = Mathf.Sin(bobTimer * 0.5f) * bobAmount * moveAmount;
        float bobY = Mathf.Abs(Mathf.Sin(bobTimer)) * bobAmount * moveAmount;
        float idleY = Mathf.Sin(Time.time * idleSpeed) * idleAmount * (1f - moveAmount);

        float x = basePos.x + bobX;
        float y = basePos.y + bobY + idleY - drop;

        // effet retro : le mouvement avance par petits pas
        x = Mathf.Round(x / pixelStep) * pixelStep;
        y = Mathf.Round(y / pixelStep) * pixelStep;

        rect.anchoredPosition = new Vector2(x, y);
    }
}