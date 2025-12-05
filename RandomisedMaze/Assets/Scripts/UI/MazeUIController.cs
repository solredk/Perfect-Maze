using UnityEngine;

public class MazeUIController : MonoBehaviour
{
    [SerializeField] private MazeTilemapRenderer mazeTilemapRenderer;
    [SerializeField] private bool autoGenerateOnStart;
    private void Start()
    {
        if (autoGenerateOnStart)
        {
            GenerateNewMaze(10);
        }
    }

    public void GenerateNewMaze(int MazeSize)
    {
        mazeTilemapRenderer.RenderMaze(MazeSize, MazeSize);
    }
}
