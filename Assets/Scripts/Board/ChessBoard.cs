using UnityEngine;

public class ChessBoard : MonoBehaviour
{
    public static ChessBoard Instance;

    public ChessPiece[,] board = new ChessPiece[8, 8];

    public GameObject piecePrefab;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SetupBoard();
    }

    void SetupBoard()
    {
        SpawnMajorPieces(PieceColor.White, 0);
        SpawnPawns(PieceColor.White, 1);

        SpawnMajorPieces(PieceColor.Black, 7);
        SpawnPawns(PieceColor.Black, 6);
    }

    void SpawnMajorPieces(PieceColor color, int y)
    {
        SpawnPiece(PieceType.Rook, color, new Vector2Int(0, y));
        SpawnPiece(PieceType.Knight, color, new Vector2Int(1, y));
        SpawnPiece(PieceType.Bishop, color, new Vector2Int(2, y));
        SpawnPiece(PieceType.Queen, color, new Vector2Int(3, y));
        SpawnPiece(PieceType.King, color, new Vector2Int(4, y));
        SpawnPiece(PieceType.Bishop, color, new Vector2Int(5, y));
        SpawnPiece(PieceType.Knight, color, new Vector2Int(6, y));
        SpawnPiece(PieceType.Rook, color, new Vector2Int(7, y));
    }

    void SpawnPawns(PieceColor color, int y)
    {
        for (int x = 0; x < 8; x++)
            SpawnPiece(PieceType.Pawn, color, new Vector2Int(x, y));
    }

    void SpawnPiece(PieceType type, PieceColor color, Vector2Int pos)
    {
        GameObject obj = Instantiate(piecePrefab);

        ChessPiece piece = obj.GetComponent<ChessPiece>();

        piece.type = type;
        piece.color = color;

        piece.SetPosition(pos);

        board[pos.x, pos.y] = piece;
    }

    public void MovePiece(Vector2Int from, Vector2Int to)
    {
        ChessPiece piece = board[from.x, from.y];

        if (piece == null)
            return;

        Vector2Int oldPos = piece.boardPosition;

        // capture
        if (board[to.x, to.y] != null)
            Destroy(board[to.x, to.y].gameObject);

        board[from.x, from.y] = null;
        board[to.x, to.y] = piece;

        piece.SetPosition(to);

        piece.hasMoved = true;

        // CASTLING
        if (piece.type == PieceType.King && Mathf.Abs(to.x - from.x) == 2)
        {
            SpecialMoves.PerformCastling(piece, to);
        }

        // EN PASSANT
        SpecialMoves.TryEnPassantCapture(piece, to);
        SpecialMoves.CheckEnPassant(piece, oldPos, to);

        // PROMOTION
        if (piece.type == PieceType.Pawn)
        {
            if (piece.color == PieceColor.White && to.y == 7)
                PromotionManager.Instance.StartPromotion(piece);

            if (piece.color == PieceColor.Black && to.y == 0)
                PromotionManager.Instance.StartPromotion(piece);
        }
        LastMoveManager.Instance.ShowLastMove(from, to);
    }

    void CheckPromotion(ChessPiece piece)
    {
        if (piece.type != PieceType.Pawn)
            return;

        if (piece.color == PieceColor.White && piece.boardPosition.y == 7)
            piece.type = PieceType.Queen;

        if (piece.color == PieceColor.Black && piece.boardPosition.y == 0)
            piece.type = PieceType.Queen;
    }
}