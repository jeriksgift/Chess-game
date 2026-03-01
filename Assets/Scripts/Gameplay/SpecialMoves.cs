using UnityEngine;

public class SpecialMoves
{
    public static ChessPiece enPassantPawn;

    public static bool CanCastle(ChessPiece king, Vector2Int target)
    {
        ChessBoard board = ChessBoard.Instance;

        if (king.hasMoved)
            return false;

        int row = king.boardPosition.y;

        bool kingSide = target.x > king.boardPosition.x;

        int rookX = kingSide ? 7 : 0;

        ChessPiece rook = board.board[rookX, row];

        if (rook == null || rook.hasMoved || rook.type != PieceType.Rook)
            return false;

        int dir = kingSide ? 1 : -1;

        for (int x = king.boardPosition.x + dir; x != rookX; x += dir)
        {
            if (board.board[x, row] != null)
                return false;
        }

        if (MoveValidator.IsKingInCheck(king.color))
            return false;

        Vector2Int step1 = king.boardPosition + new Vector2Int(dir, 0);
        Vector2Int step2 = king.boardPosition + new Vector2Int(dir * 2, 0);

        if (MoveValidator.IsSquareUnderAttack(step1, king.color))
            return false;

        if (MoveValidator.IsSquareUnderAttack(step2, king.color))
            return false;

        return true;
    }

    public static void PerformCastling(ChessPiece king, Vector2Int target)
    {
        ChessBoard board = ChessBoard.Instance;

        int row = king.boardPosition.y;

        if (target.x == 6)
        {
            ChessPiece rook = board.board[7, row];

            board.board[7, row] = null;
            board.board[5, row] = rook;

            rook.SetPosition(new Vector2Int(5, row));

            rook.hasMoved = true;
        }
        else if (target.x == 2)
        {
            ChessPiece rook = board.board[0, row];

            board.board[0, row] = null;
            board.board[3, row] = rook;

            rook.SetPosition(new Vector2Int(3, row));

            rook.hasMoved = true;
        }
    }

    public static void CheckEnPassant(ChessPiece piece, Vector2Int from, Vector2Int to)
    {
        if (piece.type != PieceType.Pawn)
            return;

        if (Mathf.Abs(to.y - from.y) == 2)
            enPassantPawn = piece;
        else
            enPassantPawn = null;
    }

    public static void TryEnPassantCapture(ChessPiece piece, Vector2Int to)
    {
        if (piece.type != PieceType.Pawn)
            return;

        if (enPassantPawn == null)
            return;

        Vector2Int pawnPos = enPassantPawn.boardPosition;

        if (to.x == pawnPos.x &&
            to.y == pawnPos.y + (piece.color == PieceColor.White ? 1 : -1))
        {
            Object.Destroy(enPassantPawn.gameObject);

            ChessBoard.Instance.board[pawnPos.x, pawnPos.y] = null;
        }
    }
}