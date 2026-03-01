using System.Collections.Generic;
using UnityEngine;

public class PieceSpriteLoader : MonoBehaviour
{
    public static PieceSpriteLoader Instance;

    public Sprite black_bishop;
    public Sprite black_king;
    public Sprite black_knight;
    public Sprite black_pawn;
    public Sprite black_queen;
    public Sprite black_rook;

    public Sprite white_bishop;
    public Sprite white_king;
    public Sprite white_knight;
    public Sprite white_pawn;
    public Sprite white_queen;
    public Sprite white_rook;

    Dictionary<string, Sprite> spriteDict;

    void Awake()
    {
        Instance = this;

        spriteDict = new Dictionary<string, Sprite>()
        {
            {"black_bishop", black_bishop},
            {"black_king", black_king},
            {"black_knight", black_knight},
            {"black_pawn", black_pawn},
            {"black_queen", black_queen},
            {"black_rook", black_rook},

            {"white_bishop", white_bishop},
            {"white_king", white_king},
            {"white_knight", white_knight},
            {"white_pawn", white_pawn},
            {"white_queen", white_queen},
            {"white_rook", white_rook},
        };
    }

    public Sprite GetSprite(PieceType type, PieceColor color)
    {
        string key = color.ToString().ToLower() + "_" + type.ToString().ToLower();
        return spriteDict[key];
    }
}