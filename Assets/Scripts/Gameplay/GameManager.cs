using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PieceColor turn = PieceColor.White;

    void Awake()
    {
        Instance = this;
    }

    public void SwitchTurn()
    {
        turn = turn == PieceColor.White ? PieceColor.Black : PieceColor.White;

        CheckHighlightManager.Instance.ClearCheck();

        if (MoveValidator.IsKingInCheck(turn))
        {
            CheckHighlightManager.Instance.ShowCheck(turn);
        }

        if (CheckmateDetector.IsCheckmate(turn))
        {
            string winner = turn == PieceColor.White ? "Black Wins" : "White Wins";
            EndGameManager.Instance.ShowEndGame("CHECKMATE\n" + winner);
        }

        if (CheckmateDetector.IsStalemate(turn))
        {
            EndGameManager.Instance.ShowEndGame("STALEMATE: Draw");
        }
    }
    public void RefreshCheckState()
    {
        CheckHighlightManager.Instance.ClearCheck();

        if (MoveValidator.IsKingInCheck(turn))
        {
            CheckHighlightManager.Instance.ShowCheck(turn);
        }
    }
}