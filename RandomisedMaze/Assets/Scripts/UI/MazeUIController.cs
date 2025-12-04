using UnityEngine;

public class MazeUIController : MonoBehaviour
{
    [SerializeField] private MazeTilemapRenderer mazeTilemapRenderer;
    [SerializeField] private int mazeWidth = 21;
    [SerializeField] private int mazeHeight = 21;
    private void Start()
    {
        GenerateNewMaze();
    }
    public void GenerateNewMaze()
    {
        mazeTilemapRenderer.RenderMaze(mazeWidth, mazeHeight);
    }
}
