using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class AstarGrid : MonoBehaviour
{
    public Tilemap tilemap; //Needs to be assigned for each level. Use SolidObjects. Currently SolidObjects 2&3 is ignored
    private Node[,] grid;
    private int width, height;
    private BoundsInt bounds;

    private void Start()
    {   
        Debug.Log("new grid");
        bounds = tilemap.cellBounds;
        width = bounds.size.x; 
        height = bounds.size.y;
        grid = new Node[width, height];

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        { 
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int tilePosition = new Vector3Int(x, y, 0);
                TileBase tile = tilemap.GetTile(tilePosition);
                bool walkable = (tile == null); 
                grid[x - bounds.xMin, y - bounds.yMin] = new Node(x, y, walkable); 
            }
        }
    }

    public List<Vector3> FindPath(Vector3 startPos, Vector3 targetPos)
    {
        Vector3Int startGridPos = tilemap.WorldToCell(startPos);
        Vector3Int targetGridPos = tilemap.WorldToCell(targetPos);
        Node startNode = grid[startGridPos.x - bounds.xMin, startGridPos.y - bounds.yMin];
        Node targetNode = grid[targetGridPos.x - bounds.xMin, targetGridPos.y - bounds.yMin];

        List<Node> openSet = new List<Node>(); 
        openSet.Add(startNode);
        HashSet<Node> closedSet = new HashSet<Node>();

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];

            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < currentNode.fCost ||
                    (openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost))
                {
                    currentNode = openSet[i];
                }
            }
            openSet.Remove(currentNode);
            closedSet.Add(currentNode);
            if (currentNode == targetNode)
                return RetracePath(startNode, targetNode);
            foreach (Node neighbor in GetNeighbors(currentNode))
            {
                if (!neighbor.walkable || closedSet.Contains(neighbor))
                    continue;
                float newGCost = currentNode.gCost + 1;
                if (newGCost < neighbor.gCost || !openSet.Contains(neighbor))
                {
                    neighbor.gCost = newGCost;
                    neighbor.hCost = GetDistance(neighbor, targetNode);
                    neighbor.parent = currentNode;

                    if (!openSet.Contains(neighbor))
                        openSet.Add(neighbor);
                }
            }
        }

        return new List<Vector3>(); 
    }

    List<Node> GetNeighbors(Node node)
{
    List<Node> neighbors = new List<Node>();
    int[,] directions = { { 0, 1 }, { 1, 0 }, { 0, -1 }, { -1, 0 } };

    for (int i = 0; i < directions.GetLength(0); i++) 
    {
        int checkX = node.x + directions[i, 0];  
        int checkY = node.y + directions[i, 1];  

        if (checkX >= bounds.xMin && checkX < bounds.xMax && checkY >= bounds.yMin && checkY < bounds.yMax)
        {
            neighbors.Add(grid[checkX - bounds.xMin, checkY - bounds.yMin]); 
         }
    }
    return neighbors;
}

    List<Vector3> RetracePath(Node startNode, Node endNode)
    {
        List<Vector3> path = new List<Vector3>();
        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(tilemap.GetCellCenterWorld(new Vector3Int(currentNode.x, currentNode.y, 0)));
            currentNode = currentNode.parent;
        }
        path.Reverse();
        return path;
    }
    int GetDistance(Node a, Node b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}


public class Node
{
    public int x, y;
    public bool walkable;
    public Node parent;
    public float gCost = float.MaxValue, hCost = float.MaxValue;
    public float fCost => gCost + hCost;

    public Node(int x, int y, bool walkable)
    {
        this.x = x;
        this.y = y;
        this.walkable = walkable;
    }
}
