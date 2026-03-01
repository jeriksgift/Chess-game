using UnityEngine;
using System.Collections.Generic;

public class InputManager : MonoBehaviour
{
    ChessPiece selectedPiece;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            Vector2Int grid = new Vector2Int(Mathf.RoundToInt(world.x),
                                             Mathf.RoundToInt(world.y));

            HandleClick(grid);
        }
    }

    void HandleClick(Vector2Int pos)
    {
        // Ignore clicks outside the board
        if (pos.x < 0 || pos.x > 7 || pos.y < 0 || pos.y > 7)
        {
            selectedPiece = null;
            HighlightManager.Instance.ClearHighlights();
            return;
        }

        ChessPiece piece = ChessBoard.Instance.board[pos.x, pos.y];

        if (selectedPiece == null)
        {
            if (piece != null && piece.color == GameManager.Instance.turn)
            {
                selectedPiece = piece;
                SelectionManager.Instance.ShowGlow(piece);
                HighlightManager.Instance.ShowHighlights(piece);
            }
        }
        else
        {
            List<Vector2Int> moves = MoveValidator.GetLegalMoves(selectedPiece);

            if (moves.Contains(pos))
            {
                ChessBoard.Instance.MovePiece(selectedPiece.boardPosition, pos);

                GameManager.Instance.SwitchTurn();
            }
            SelectionManager.Instance.ClearGlow();
            HighlightManager.Instance.ClearHighlights();
            selectedPiece = null;
        }
    }
}