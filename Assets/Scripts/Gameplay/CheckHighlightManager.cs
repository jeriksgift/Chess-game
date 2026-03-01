using UnityEngine;

public class CheckHighlightManager : MonoBehaviour
{
    public static CheckHighlightManager Instance;

    public GameObject checkPrefab;

    GameObject checkTile;

    void Awake()
    {
        Instance = this;
    }

    public void ShowCheck(PieceColor color)
    {
        ClearCheck();

        Vector2Int kingPos = MoveValidator.FindKing(color);

        checkTile = Instantiate(checkPrefab);

        checkTile.transform.position =
            new Vector3(kingPos.x, kingPos.y, -0.8f);
    }

    public void ClearCheck()
    {
        if (checkTile)
            Destroy(checkTile);
    }
}