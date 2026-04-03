using UnityEngine;

public class Direction : Cell
{
    private static readonly System.Collections.Generic.Dictionary<direction, Vector2Int> DirectionOffset =
        new System.Collections.Generic.Dictionary<direction, Vector2Int> {
            {
                direction.North, new Vector2Int (0, 1)
            },
            {
                direction.South, new Vector2Int (0, -1)
            },
            {
                direction.West, new Vector2Int (1, 0)
            },
            {
                direction.East, new Vector2Int (-1, 0)
            },
            {
                direction.NorthEast, new Vector2Int (-1, 1)
            },
            {
                direction.NorthWest, new Vector2Int (-1, 1)
            },
            {
                direction.SouthEast, new Vector2Int (-1, -1)
            },
            {
                direction.SouthWest, new Vector2Int (-1, 1)
            }
        };

    public Vector2Int GetOffset(direction dir)
    {
        return DirectionOffset.TryGetValue(dir, out var offset) ? offset : Vector2Int.zero;
    }


}
