using UnityEngine;
using System.Collections.Generic;

public class MazeGenerator : MonoBehaviour
{
    private int width;
    private int height;
    private int[,] grid;

    public int[,] GenerateMaze(int width, int height)
    {
        this.width = width | 1;
        this.height = height | 1;

        grid = new int[this.width, this.height];

        for (int x = 0; x < this.width; x++)
            for (int y = 0; y < this.height; y++)
                grid[x, y] = 1;

        CarvePaths(1, 1);

        grid[1, 1] = 2;
        grid[this.width - 2, this.height - 2] = 3;

        return grid;
    }

    private void CarvePaths(int startX, int startY)
    {
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        stack.Push(new Vector2Int(startX, startY));

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek(); 
            int x = current.x;
            int y = current.y;

            List<Vector2Int> dirs = new List<Vector2Int>()
        {
            new Vector2Int(0, 2),
            new Vector2Int(0, -2),
            new Vector2Int(2, 0),
            new Vector2Int(-2, 0)
        };

            ShuffleDirections(dirs);

            bool carved = false;

            foreach (var dir in dirs)
            {
                int nx = x + dir.x;
                int ny = y + dir.y;

                if (IsInsideGrid(nx, ny) && grid[nx, ny] == 1)
                {
                    grid[x + dir.x / 2, y + dir.y / 2] = 0;
                    grid[nx, ny] = 0; // cel vrij maken
                    stack.Push(new Vector2Int(nx, ny));
                    carved = true;
                    break; 
                }
            }

            if (!carved)
            {
                stack.Pop();
            }
        }
    }

    private bool IsInsideGrid(int x, int y)
    {
        return x > 0 && y > 0 && x < width - 1 && y < height - 1;
    }

    private void ShuffleDirections(List<Vector2Int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rnd = Random.Range(i, list.Count);
            var temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }
    }
}