using UnityEngine;

public class PromotionManager : MonoBehaviour
{
    public static PromotionManager Instance;

    ChessPiece pawnToPromote;

    public GameObject promotionPanel;

    void Awake()
    {
        Instance = this;

        promotionPanel.SetActive(false);
    }

    public void StartPromotion(ChessPiece pawn)
    {
        pawnToPromote = pawn;

        promotionPanel.SetActive(true);
    }

    public void PromoteToQueen()
    {
        Promote(PieceType.Queen);
    }

    public void PromoteToRook()
    {
        Promote(PieceType.Rook);
    }

    public void PromoteToBishop()
    {
        Promote(PieceType.Bishop);
    }

    public void PromoteToKnight()
    {
        Promote(PieceType.Knight);
    }

    void Promote(PieceType type)
    {
        if (pawnToPromote == null)
            return;

        pawnToPromote.type = type;

        pawnToPromote.SetPosition(pawnToPromote.boardPosition);

        pawnToPromote = null;

        promotionPanel.SetActive(false);

        GameManager.Instance.RefreshCheckState();
    }
}