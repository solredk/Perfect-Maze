using UnityEngine;

public class LevelCompleted : MonoBehaviour
{
    [SerializeField] private MazeTilemapRenderer mazeTilemapRenderer;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        mazeTilemapRenderer.RenderMaze(50, 50);
    }
}
