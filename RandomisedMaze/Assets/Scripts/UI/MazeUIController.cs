using UnityEngine;

public class MazeUIController : MonoBehaviour
{
    [SerializeField] private MazeTilemapRenderer mazeTilemapRenderer;
    //[SerializeField] private int mazeWidth = 21;
    //[SerializeField] private int mazeHeight = 21;
    private void Start()
    {
        
    }

    public void GenerateNewMaze(int MazeSize)
    {
        mazeTilemapRenderer.RenderMaze(MazeSize, MazeSize);
    }
}
