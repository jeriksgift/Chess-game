using UnityEngine;

public class LastMoveManager : MonoBehaviour
{
    public static LastMoveManager Instance;

    public GameObject highlightPrefab;

    GameObject fromTile;
    GameObject toTile;

    void Awake()
    {
        Instance = this;
    }

    public void ShowLastMove(Vector2Int from, Vector2Int to)
    {
        ClearLastMove();

        fromTile = Instantiate(highlightPrefab);
        toTile = Instantiate(highlightPrefab);

        fromTile.transform.position = new Vector3(from.x, from.y, -0.7f);
        toTile.transform.position = new Vector3(to.x, to.y, -0.7f);
    }

    void ClearLastMove()
    {
        if (fromTile) Destroy(fromTile);
        if (toTile) Destroy(toTile);
    }
}