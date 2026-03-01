using UnityEngine;

public class BoardGenerator : MonoBehaviour
{
    public GameObject lightTilePrefab;
    public GameObject darkTilePrefab;

    public int boardSize = 8;

    void Start()
    {
        GenerateBoard();
    }

    void GenerateBoard()
    {
        for (int x = 0; x < boardSize; x++)
        {
            for (int y = 0; y < boardSize; y++)
            {
                GameObject tile;

                if ((x + y) % 2 == 0)
                    tile = Instantiate(darkTilePrefab, transform);
                else
                    tile = Instantiate(lightTilePrefab, transform);

                tile.transform.position = new Vector2(x, y);
                tile.name = $"Tile {x},{y}";
            }
        }
    }
}