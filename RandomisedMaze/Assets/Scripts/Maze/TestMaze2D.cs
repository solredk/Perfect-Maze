using UnityEngine;

public class TestMaze2D : MonoBehaviour
{
    public MazeRenderer renderer;

    void Start()
    {
        renderer.RenderMaze(10, 10);
    }
}
