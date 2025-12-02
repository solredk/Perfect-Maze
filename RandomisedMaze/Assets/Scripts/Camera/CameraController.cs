using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform mazeTransform;

    [SerializeField] private float cellSize = 1f;
    [SerializeField] private int mazeWidth = 10;
    [SerializeField] private int mazeHeight = 10;
    [SerializeField] private float padding = 1f;
    
    private Camera cam;
    
    void Start()
    {
        cam = GetComponent<Camera>();
        AdjustCamera();
    }

    private void AdjustCamera()
    {
        // calculate where the middle of the maze is
        Vector3 center = new Vector3((mazeWidth - 1) * cellSize / 2f, (mazeHeight - 1) * cellSize / 2f, -10f);
        cam.transform.position = center;

        
        float verticalSize = (mazeHeight * cellSize) / 2f + padding;
        float horizontalSize = (mazeWidth * cellSize) / 2f / cam.aspect + padding;

        cam.orthographicSize = Mathf.Max(verticalSize, horizontalSize);
    }
}
