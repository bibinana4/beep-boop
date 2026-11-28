using UnityEngine;

public class HealthPos : MonoBehaviour
{
    public int ChangeX = 0;

    private RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    public void ChangePos(int Pos)
    {
        if (rect == null) rect = GetComponent<RectTransform>();

        Vector2 p = rect.anchoredPosition;
        float newX = p.x + (Pos * 4);

        if (newX < -200) newX = -200;
        else if (newX > 200) newX = 200;

        ChangeX = Pos * 4;
        rect.anchoredPosition = new Vector2(newX, p.y);
        Debug.Log("Bar x position = " + newX);
    }
}