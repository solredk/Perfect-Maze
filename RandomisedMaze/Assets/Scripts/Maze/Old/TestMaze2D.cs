using UnityEngine;

public class TestMaze2D : MonoBehaviour
{
    public MazeTilemapRenderer r;

    void Start()
    {
        r.RenderMaze(10, 10);
    }
}
