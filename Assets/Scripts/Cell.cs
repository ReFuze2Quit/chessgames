using JetBrains.Annotations;
using UnityEngine;

public class Cell : MonoBehaviour
{
    public int cellHeight;
    public int cellWidth;
    public Vector2Int position;
    public Color cellColor;


    public Cell() { 
    
    }

    public Vector2Int GetCellPosition()
    {
        return position;
    }

    public void SetCellPosition(int x, int y)
    {
        position = new Vector2Int(x, y);
    }

    public Color GetCellColour()
    {
        return cellColor;
    }

    public void SetCellColour(Color color)
    {
        cellColor = color;
        GetComponent<SpriteRenderer>().color = color;
    }

}

public enum direction
{
    North,
    South,
    West,
    East,
    NorthEast,
    NorthWest,
    SouthWest,
    SouthEast
}