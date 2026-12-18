using UnityEngine;

public class Alien : MonoBehaviour
{
    public int Points { get; private set; }
    public int Row { get; private set; }

    public void Configure(int row, int points, Color color, Vector3 scale)
    {
        Row = row;
        Points = points;
        transform.localScale = scale;
        GetComponent<SpriteRenderer>().color = color;
    }

    public void Kill()
    {
        gameObject.SetActive(false);
        GameEvents.RaiseAlienDestroyed(this);
    }
}
