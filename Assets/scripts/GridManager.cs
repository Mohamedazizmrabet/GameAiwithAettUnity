using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;
    public Tilemap wallTilemap;

    void Awake() => Instance = this;

    public bool IsWalkable(Vector3Int cellPos)
    {
        return !wallTilemap.HasTile(cellPos);
    }

    public Vector3Int WorldToCell(Vector3 worldPos)
    {
        return wallTilemap.WorldToCell(worldPos);
    }

    public Vector3 CellToWorld(Vector3Int cellPos)
    {
        return wallTilemap.GetCellCenterWorld(cellPos);
    }
}