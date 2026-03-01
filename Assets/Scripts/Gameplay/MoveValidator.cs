using System.Collections.Generic;
using UnityEngine;

public class MoveValidator
{
    public static List<Vector2Int> GetLegalMoves(ChessPiece piece)
    {
        List<Vector2Int> moves = MoveGenerator.GetMoves(piece);
        List<Vector2Int> legal = new List<Vector2Int>();

        foreach (var m in moves)
        {
            if (IsLegalMove(piece, m))
                legal.Add(m);
        }

        return legal;
    }

    static bool IsLegalMove(ChessPiece piece, Vector2Int target)
    {
        ChessBoard board = ChessBoard.Instance;

        Vector2Int from = piece.boardPosition;

        ChessPiece captured = board.board[target.x, target.y];

        board.board[from.x, from.y] = null;
        board.board[target.x, target.y] = piece;

        piece.boardPosition = target;

        bool check = IsKingInCheck(piece.color);

        board.board[from.x, from.y] = piece;
        board.board[target.x, target.y] = captured;

        piece.boardPosition = from;

        if (piece.type == PieceType.King)
        {
            if (IsSquareNearEnemyKing(target, piece.color))
                return false;
        }

        return !check;
    }

    public static bool IsKingInCheck(PieceColor color)
    {
        ChessPiece[,] board = ChessBoard.Instance.board;

        Vector2Int kingPos = FindKing(color);

        foreach (var p in board)
        {
            if (p == null || p.color == color)
                continue;

            var moves = MoveGenerator.GetMoves(p, true);
            if (moves.Contains(kingPos))
                return true;
        }

        return false;
    }

    public static Vector2Int FindKing(PieceColor color)
    {
        ChessPiece[,] board = ChessBoard.Instance.board;

        foreach (var p in board)
        {
            if (p != null && p.type == PieceType.King && p.color == color)
                return p.boardPosition;
        }

        return Vector2Int.zero;
    }
    static bool IsSquareNearEnemyKing(Vector2Int pos, PieceColor color)
    {
        ChessPiece[,] board = ChessBoard.Instance.board;

        foreach (ChessPiece piece in board)
        {
            if (piece == null)
                continue;

            if (piece.type != PieceType.King)
                continue;

            if (piece.color == color)
                continue;

            Vector2Int enemyKing = piece.boardPosition;

            if (Mathf.Abs(enemyKing.x - pos.x) <= 1 &&
                Mathf.Abs(enemyKing.y - pos.y) <= 1)
            {
                return true;
            }
        }

        return false;
    }
    public static bool IsSquareUnderAttack(Vector2Int square, PieceColor color)
    {
        ChessPiece[,] board = ChessBoard.Instance.board;

        foreach (ChessPiece piece in board)
        {
            if (piece == null)
                continue;

            if (piece.color == color)
                continue;

            // IMPORTANT: attack calculation must disable castling
            var moves = MoveGenerator.GetMoves(piece, true);

            if (moves.Contains(square))
                return true;
        }

        return false;
    }
}