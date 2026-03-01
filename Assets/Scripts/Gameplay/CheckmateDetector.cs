using System.Collections.Generic;
using UnityEngine;

public class CheckmateDetector
{
    public static bool IsCheckmate(PieceColor color)
    {
        if (!MoveValidator.IsKingInCheck(color))
            return false;

        if (HasAnyLegalMove(color))
            return false;

        return true;
    }

    public static bool IsStalemate(PieceColor color)
    {
        if (MoveValidator.IsKingInCheck(color))
            return false;

        if (HasAnyLegalMove(color))
            return false;

        return true;
    }

    static bool HasAnyLegalMove(PieceColor color)
    {
        ChessPiece[,] board = ChessBoard.Instance.board;

        foreach (ChessPiece piece in board)
        {
            if (piece == null || piece.color != color)
                continue;

            List<Vector2Int> moves = MoveValidator.GetLegalMoves(piece);

            if (moves.Count > 0)
                return true;
        }

        return false;
    }
}