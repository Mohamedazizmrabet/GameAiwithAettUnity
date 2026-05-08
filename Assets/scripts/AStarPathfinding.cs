using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinding : MonoBehaviour
{
    public static List<Vector3> FindPath(Vector3 startPos, Vector3 targetPos)
    {
        GridManager grid = GridManager.Instance;
        Vector3Int start = grid.WorldToCell(startPos);
        Vector3Int target = grid.WorldToCell(targetPos);

        List<Vector3Int> openSet = new List<Vector3Int>();
        HashSet<Vector3Int> closedSet = new HashSet<Vector3Int>();
        Dictionary<Vector3Int, Vector3Int> cameFrom = new Dictionary<Vector3Int, Vector3Int>();
        Dictionary<Vector3Int, float> gScore = new Dictionary<Vector3Int, float>();
        Dictionary<Vector3Int, float> fScore = new Dictionary<Vector3Int, float>();

        openSet.Add(start);
        gScore[start] = 0;
        fScore[start] = Heuristic(start, target);

        while (openSet.Count > 0)
        {
            Vector3Int current = GetLowest(openSet, fScore);
            if (current == target)
                return ReconstructPath(cameFrom, current, grid);

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (Vector3Int neighbor in GetNeighbors(current))
            {
                if (closedSet.Contains(neighbor)) continue;
                if (!grid.IsWalkable(neighbor)) continue;

                float tentativeG = gScore.GetValueOrDefault(current, Mathf.Infinity) + 1;

                if (tentativeG < gScore.GetValueOrDefault(neighbor, Mathf.Infinity))
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;
                    fScore[neighbor] = tentativeG + Heuristic(neighbor, target);

                    if (!openSet.Contains(neighbor))
                        openSet.Add(neighbor);
                }
            }
        }
        return null;
    }

    static float Heuristic(Vector3Int a, Vector3Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    static Vector3Int GetLowest(List<Vector3Int> list, Dictionary<Vector3Int, float> fScore)
    {
        Vector3Int lowest = list[0];
        foreach (var node in list)
            if (fScore.GetValueOrDefault(node, Mathf.Infinity) < fScore.GetValueOrDefault(lowest, Mathf.Infinity))
                lowest = node;
        return lowest;
    }

    static List<Vector3Int> GetNeighbors(Vector3Int cell)
    {
        return new List<Vector3Int>
        {
            cell + Vector3Int.up,
            cell + Vector3Int.down,
            cell + Vector3Int.left,
            cell + Vector3Int.right
        };
    }

    static List<Vector3> ReconstructPath(Dictionary<Vector3Int, Vector3Int> cameFrom, Vector3Int current, GridManager grid)
    {
        List<Vector3> path = new List<Vector3>();
        while (cameFrom.ContainsKey(current))
        {
            path.Add(grid.CellToWorld(current));
            current = cameFrom[current];
        }
        path.Reverse();
        return path;
    }
}