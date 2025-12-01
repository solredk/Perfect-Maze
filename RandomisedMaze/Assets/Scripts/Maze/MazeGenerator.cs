using UnityEngine;
using System.Collections.Generic;

public class MazeGenerator : MonoBehaviour
{
    private int width;
    private int height;
    private MazeCell[,] grid;

    public MazeGenerator(int width, int height)
    {
        this.width = width;
        this.height = height;

        grid = new MazeCell[width, height];

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                grid[x, y] = new MazeCell();
    }

    public MazeCell[,] Generate()
    {
        DFS(0, 0);
        return grid;
    }

    private void DFS(int x, int y)
    {
        grid[x, y].visited = true;

        foreach (Vector2Int dir in ShuffleDirections())
        {
            int nx = x + dir.x;
            int ny = y + dir.y;

            if (IsInside(nx, ny) && !grid[nx, ny].visited)
            {
                RemoveWallBetween(x, y, nx, ny);
                DFS(nx, ny);
            }
        }
    }

    private void RemoveWallBetween(int x, int y, int nx, int ny)
    {
        if (nx == x && ny == y + 1) // north
        {
            grid[x, y].north = false;
            grid[nx, ny].south = false;
        }
        else if (nx == x && ny == y - 1) // south
        {
            grid[x, y].south = false;
            grid[nx, ny].north = false;
        }
        else if (nx == x + 1 && ny == y) // east
        {
            grid[x, y].east = false;
            grid[nx, ny].west = false;
        }
        else if (nx == x - 1 && ny == y) // west
        {
            grid[x, y].west = false;
            grid[nx, ny].east = false;
        }
    }

    private bool IsInside(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }

    private List<Vector2Int> ShuffleDirections()
    {
        // the 4 possible directions (N, S, E, W)
        List<Vector2Int> directions = new List<Vector2Int>
    {
        new Vector2Int(0, 1),   // north
        new Vector2Int(0, -1),  // south
        new Vector2Int(1, 0),   // east
        new Vector2Int(-1, 0)   // West
    };

        for (int i = 0; i < directions.Count; i++)
        {
            int randomIndex = Random.Range(i, directions.Count);

            // switch curent direction with random direction
            Vector2Int temp = directions[i];
            directions[i] = directions[randomIndex];
            directions[randomIndex] = temp;
        }

        return directions;
    }

}
