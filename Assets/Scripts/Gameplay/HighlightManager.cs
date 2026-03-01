using System.Collections.Generic;
using UnityEngine;

public class HighlightManager : MonoBehaviour
{
    public static HighlightManager Instance;

    public GameObject moveHighlightPrefab;
    public GameObject captureHighlightPrefab;

    List<GameObject> highlights = new List<GameObject>();

    void Awake()
    {
        Instance = this;
    }

    public void ShowHighlights(ChessPiece piece)
    {
        ClearHighlights();

        var moves = MoveValidator.GetLegalMoves(piece);

        foreach (var move in moves)
        {
            GameObject tile;

            ChessPiece target = ChessBoard.Instance.board[move.x, move.y];

            if (target != null && target.color != piece.color)
                tile = Instantiate(captureHighlightPrefab);
            else
                tile = Instantiate(moveHighlightPrefab);

            tile.transform.position = new Vector3(move.x, move.y, -0.5f);

            highlights.Add(tile);
        }
    }

    public void ClearHighlights()
    {
        foreach (var h in highlights)
            Destroy(h);

        highlights.Clear();
    }
}