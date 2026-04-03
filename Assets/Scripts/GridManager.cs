using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int gridWidth = 8;
    [SerializeField] private int gridHeight = 8;
    [SerializeField] private GameObject cellPrefab;

    private Dictionary<string, Sprite> spriteMap;
    public List<Entity> entities = new List<Entity>();
    //[SerializeField] private GameObject entityPrefab;

    private Cell[,] grid;

    [SerializeField] private Camera mainCamera;

    private void CentreCamera()
    {
        float centreX = (gridWidth-1) / 2f;
        float centreY = (gridHeight-1) / 2f;

        mainCamera.transform.position = new Vector3(centreX, centreY, -10f);
        mainCamera.orthographic = true;
        mainCamera.orthographicSize = Mathf.Max(gridWidth, gridHeight) / 2f + 1f;
        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        mainCamera.backgroundColor = new Color(0.15f, 0.15f, 0.15f);
    }
    private void Start()
    {
        generateGrid();
        CentreCamera();
        LoadEntity();
        populateGrid();
    }

    //Grid generation
    private void generateGrid()
    {
        grid = new Cell[gridHeight, gridWidth];

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector3 worldPosition = new Vector3(x, y, 0f);

                GameObject cellObject = Instantiate(cellPrefab, worldPosition, Quaternion.identity);
                cellObject.transform.parent = transform;

                Cell cell = cellObject.GetComponent<Cell>();

                cell.SetCellPosition(x, y);
                cell.SetCellColour(checkCellColour(cell));

                grid[y, x] = cell;
            }
        }
    }

    //Entity generation
    public void populateGrid()
    {
        SpawnEntity("wPawn", new Vector2Int(0, 1));
        SpawnEntity("wPawn", new Vector2Int(1, 1));
        SpawnEntity("wPawn", new Vector2Int(2, 1));
        SpawnEntity("wPawn", new Vector2Int(3, 1));
        SpawnEntity("wPawn", new Vector2Int(4, 1));
        SpawnEntity("wPawn", new Vector2Int(5, 1));
        SpawnEntity("wPawn", new Vector2Int(6, 1));
        SpawnEntity("wPawn", new Vector2Int(7, 1));

        SpawnEntity("bPawn", new Vector2Int(1, 6));
        SpawnEntity("bPawn", new Vector2Int(2, 6));
        SpawnEntity("bPawn", new Vector2Int(3, 6));
        SpawnEntity("bPawn", new Vector2Int(4, 6));
        SpawnEntity("bPawn", new Vector2Int(5, 6));
        SpawnEntity("bPawn", new Vector2Int(6, 6));
        SpawnEntity("bPawn", new Vector2Int(7, 6));
        SpawnEntity("bPawn", new Vector2Int(0, 6));

        SpawnEntity("wRook", new Vector2Int(0, 0));
        SpawnEntity("wRook", new Vector2Int(7, 0));
        SpawnEntity("bRook", new Vector2Int(0, 7));
        SpawnEntity("bRook", new Vector2Int(7, 7));

        SpawnEntity("bBishop", new Vector2Int(2, 7));
        SpawnEntity("bBishop", new Vector2Int(5, 7));
        SpawnEntity("wBishop", new Vector2Int(2, 0));
        SpawnEntity("wBishop", new Vector2Int(5, 0));

        SpawnEntity("bKnight", new Vector2Int(1, 7));
        SpawnEntity("bKnight", new Vector2Int(6, 7));
        SpawnEntity("wKnight", new Vector2Int(1, 0));
        SpawnEntity("wKnight", new Vector2Int(6, 0));

        SpawnEntity("wQueen", new Vector2Int(3, 0));
        SpawnEntity("bQueen", new Vector2Int(3, 7));

        SpawnEntity("wKing", new Vector2Int(4, 0));
        SpawnEntity("bKing", new Vector2Int(4, 7));

    }

    public void LoadEntity()
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>("pieces");
        spriteMap = new Dictionary<string, Sprite>();
        foreach (Sprite sprite in sprites)
        {
            spriteMap[sprite.name] = sprite;
        }
    }

    public Entity SpawnEntity(string spriteName, Vector2Int gridPosition)
    {

        Vector3 worldPosition = GridToWorld(gridPosition);
        GameObject entityObject = new GameObject(spriteName);
        entityObject.transform.position = worldPosition;
        SpriteRenderer sR = entityObject.AddComponent<SpriteRenderer>();
        sR.sprite = spriteMap[spriteName];
        sR.sortingOrder = 1;

        Entity entity = entityObject.AddComponent<Entity>();
        entity.Initialise(sR, spriteMap[spriteName], gridPosition, this);

        entities.Add(entity);
        return entity;
    }

    //Give chess board pattern
    public Color checkCellColour(Cell cell)
    {
        Vector2Int position = cell.GetCellPosition();
        if ((position.x + position.y) % 2 == 0)
        {
            return Color.white;
        }
        return Color.black;
    }

    //"Map" grid coordinates to world coordinates
    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        return new Vector3(gridPos.x, gridPos.y, -1f);
    }   
}
