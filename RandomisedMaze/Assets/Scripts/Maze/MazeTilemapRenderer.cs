using System.Net;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MazeTilemapRenderer : MonoBehaviour
{
    [Header("Tilemap")]
    [SerializeField] private Tilemap tilemap;

    [SerializeField] private GameObject player;
    [SerializeField] private GameObject endPoint;
    [SerializeField] private GameObject startPoint;



    [Header("Tiles")]
    [SerializeField] private TileBase floorTile;  // 0
    [SerializeField] private TileBase wallTile;   // 1
    [SerializeField] private TileBase startTile;  // 2
    [SerializeField] private TileBase endTile;    // 3

    [Header("Camera")]
    [SerializeField] private CameraController cameraController;

    private MazeGenerator generator;

    private void Awake()
    {
        generator = GetComponent<MazeGenerator>();
    }

    public void RenderMaze(int width, int height)
    {
        width = Mathf.Clamp(width, 10, 250);
        height = Mathf.Clamp(height, 10, 250);

        tilemap.ClearAllTiles();

        int[,] maze = generator.GenerateMaze(width, height);
        cameraController.AdjustCameraToMaze(width, height);
        for (int x = 0; x < maze.GetLength(0); x++)
        {
            for (int y = 0; y < maze.GetLength(1); y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                switch (maze[x, y])
                {
                    case 0:
                        tilemap.SetTile(pos, floorTile);
                        break;
                    case 1:
                        tilemap.SetTile(pos, wallTile);
                        break;
                    case 2:
                        if (startPoint != null && player != null)
                        {
                            startPoint.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0);
                            player.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0);
                        }
                        break;
                    case 3:
                        if (endPoint != null)
                        endPoint.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0);
                        break;
                }
            }
        }
    }
}