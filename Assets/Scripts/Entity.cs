using System;
using UnityEngine;

public class Entity : MonoBehaviour
{

    [SerializeField] private Vector2Int gridPosition;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private Boolean player;
    public Vector2Int GridPosition => gridPosition;
    public int value;


    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            Debug.LogError("SpriteRenderer not found on Entity");
    }

    public void SetSprite()
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>("pieces");
        spriteRenderer.sprite = sprites[0];
    }

    public void Initialise(SpriteRenderer sr, Sprite sprite, Vector2Int startPosition, GridManager gridManager)
    {
        spriteRenderer = sr;
        spriteRenderer.sprite = sprite;
        SetGridPosition(startPosition, gridManager);
    }

    public void SetGridPosition(Vector2Int newPos, GridManager gridMan)
    {
        gridPosition = newPos;
        transform.position = gridMan.GridToWorld(newPos);
    }

    public Vector2Int GetGridPosition()
    {
        return gridPosition;
    }

    public void SetPlayer(Boolean player)
    {
        player = true;
    }

    public void SetEnemy(Boolean player) 
    {
        player = false;
    }

    public Boolean IsPlayer()
    {
        return player;
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
