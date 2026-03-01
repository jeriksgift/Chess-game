using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance;

    public GameObject glowPrefab;

    GameObject currentGlow;

    void Awake()
    {
        Instance = this;
    }

    public void ShowGlow(ChessPiece piece)
    {
        ClearGlow();

        currentGlow = Instantiate(glowPrefab);

        currentGlow.transform.position =
            new Vector3(piece.boardPosition.x, piece.boardPosition.y, -0.6f);
    }

    public void ClearGlow()
    {
        if (currentGlow != null)
            Destroy(currentGlow);
    }
}