using UnityEngine;

public class MazeRenderer : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject wallPrefab;

    [Header("Maze Settings")]
    [SerializeField] private float cellSize = 1f;

    private MazeGenerator generator;

    private void Awake()
    {
        generator = GetComponent<MazeGenerator>();
    }

    public void RenderMaze(int width, int height)
    {
        //generator.Init(width, height);
        //MazeCell[,] maze = generator.Generate();

        // remove old walls
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        // place new walls
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 cellPos = new Vector3(x * cellSize, y * cellSize, 0);

                //MazeCell cell = maze[x, y];

                //// north
                //if (cell.north)
                //    SpawnWall(cellPos + new Vector3(0, cellSize / 2, 0));

                //// south
                //if (cell.south)
                //    SpawnWall(cellPos + new Vector3(0, -cellSize / 2, 0));

                //// east
                //if (cell.east)
                //    SpawnWall(cellPos + new Vector3(cellSize / 2, 0, 0), 90);

                //// west
                //if (cell.west)
                //    SpawnWall(cellPos + new Vector3(-cellSize / 2, 0, 0), 90);
            }
        }
    }

    private void SpawnWall(Vector3 position, float rotation = 0f)
    {
        GameObject wall = Instantiate(wallPrefab, position, Quaternion.Euler(0, 0, rotation), transform);
    }
}