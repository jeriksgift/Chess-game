using UnityEngine;

public class ChessPiece : MonoBehaviour
{
    public PieceType type;
    public PieceColor color;

    public Vector2Int boardPosition;

    public bool hasMoved = false;

    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetPosition(Vector2Int pos)
    {
        boardPosition = pos;

        transform.position = new Vector3(pos.x, pos.y, -1);

        sr.sprite = PieceSpriteLoader.Instance.GetSprite(type, color);
    }
}