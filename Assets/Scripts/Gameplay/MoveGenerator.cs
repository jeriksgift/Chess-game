using System.Collections.Generic;
using UnityEngine;

public class MoveGenerator
{
    public static List<Vector2Int> GetMoves(ChessPiece piece, bool forAttack = false)
    {
        switch (piece.type)
        {
            case PieceType.Pawn:
                return PawnMoves(piece);

            case PieceType.Rook:
                return RookMoves(piece);

            case PieceType.Bishop:
                return BishopMoves(piece);

            case PieceType.Knight:
                return KnightMoves(piece);

            case PieceType.Queen:
                return QueenMoves(piece);

            case PieceType.King:
                return KingMoves(piece, forAttack);
        }

        return new List<Vector2Int>();
    }

    static List<Vector2Int> PawnMoves(ChessPiece piece)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        ChessPiece[,] board = ChessBoard.Instance.board;

        Vector2Int pos = piece.boardPosition;

        int dir = piece.color == PieceColor.White ? 1 : -1;

        // ----------------
        // Forward movement
        // ----------------

        Vector2Int forward = pos + new Vector2Int(0, dir);

        if (IsInside(forward) && board[forward.x, forward.y] == null)
            moves.Add(forward);

        // First double step
        Vector2Int doubleForward = pos + new Vector2Int(0, dir * 2);

        if ((piece.color == PieceColor.White && pos.y == 1) ||
            (piece.color == PieceColor.Black && pos.y == 6))
        {
            if (board[forward.x, forward.y] == null &&
                board[doubleForward.x, doubleForward.y] == null)
            {
                moves.Add(doubleForward);
            }
        }

        // ----------------
        // Normal captures
        // ----------------

        Vector2Int[] attacks =
        {
        pos + new Vector2Int(1, dir),
        pos + new Vector2Int(-1, dir)
    };

        foreach (var a in attacks)
        {
            if (!IsInside(a))
                continue;

            ChessPiece target = board[a.x, a.y];

            if (target != null && target.color != piece.color)
                moves.Add(a);
        }

        // ----------------
        // En Passant
        // ----------------

        ChessPiece enPassantPawn = SpecialMoves.enPassantPawn;

        if (enPassantPawn != null)
        {
            Vector2Int pawnPos = enPassantPawn.boardPosition;

            if (pawnPos.y == pos.y && Mathf.Abs(pawnPos.x - pos.x) == 1)
            {
                Vector2Int enPassantSquare = pawnPos + new Vector2Int(0, dir);

                moves.Add(enPassantSquare);
            }
        }

        return moves;
    }

    static List<Vector2Int> RookMoves(ChessPiece piece)
    {
        return SlideMoves(piece, new Vector2Int[]{
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        });
    }

    static List<Vector2Int> BishopMoves(ChessPiece piece)
    {
        return SlideMoves(piece, new Vector2Int[]{
            new Vector2Int(1,1),
            new Vector2Int(-1,1),
            new Vector2Int(1,-1),
            new Vector2Int(-1,-1)
        });
    }

    static List<Vector2Int> QueenMoves(ChessPiece piece)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        moves.AddRange(RookMoves(piece));
        moves.AddRange(BishopMoves(piece));

        return moves;
    }

    static List<Vector2Int> KnightMoves(ChessPiece piece)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        ChessPiece[,] board = ChessBoard.Instance.board;

        Vector2Int pos = piece.boardPosition;

        int[,] offsets =
        {
        {1,2},{2,1},{-1,2},{-2,1},
        {1,-2},{2,-1},{-1,-2},{-2,-1}
    };

        for (int i = 0; i < 8; i++)
        {
            Vector2Int target = pos + new Vector2Int(offsets[i, 0], offsets[i, 1]);

            if (!IsInside(target))
                continue;

            ChessPiece targetPiece = board[target.x, target.y];

            // empty square
            if (targetPiece == null)
            {
                moves.Add(target);
            }
            // enemy piece
            else if (targetPiece.color != piece.color)
            {
                moves.Add(target);
            }
            // friendly piece → ignore
        }

        return moves;
    }

    static List<Vector2Int> KingMoves(ChessPiece piece, bool forAttack)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        ChessPiece[,] board = ChessBoard.Instance.board;

        Vector2Int pos = piece.boardPosition;

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                    continue;

                Vector2Int target = pos + new Vector2Int(x, y);

                if (!IsInside(target))
                    continue;

                ChessPiece targetPiece = board[target.x, target.y];

                if (targetPiece == null || targetPiece.color != piece.color)
                    moves.Add(target);
            }
        }

        // DO NOT evaluate castling during attack calculation
        if (!forAttack && !piece.hasMoved)
        {
            Vector2Int kingSide = new Vector2Int(pos.x + 2, pos.y);
            Vector2Int queenSide = new Vector2Int(pos.x - 2, pos.y);

            if (SpecialMoves.CanCastle(piece, kingSide))
                moves.Add(kingSide);

            if (SpecialMoves.CanCastle(piece, queenSide))
                moves.Add(queenSide);
        }

        return moves;
    }

    static List<Vector2Int> SlideMoves(ChessPiece piece, Vector2Int[] dirs)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        ChessPiece[,] board = ChessBoard.Instance.board;

        foreach (var d in dirs)
        {
            Vector2Int pos = piece.boardPosition;

            while (true)
            {
                pos += d;

                if (!IsInside(pos))
                    break;

                if (board[pos.x, pos.y] == null)
                {
                    moves.Add(pos);
                }
                else
                {
                    if (board[pos.x, pos.y].color != piece.color)
                        moves.Add(pos);

                    break;
                }
            }
        }

        return moves;
    }

    static bool IsInside(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < 8 && pos.y >= 0 && pos.y < 8;
    }
}