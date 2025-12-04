using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform mazeTransform;

    [SerializeField] private float cellSize = 1f;
    [SerializeField] private float padding = 2f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    public void AdjustCameraToMaze(int mazeWidth, int mazeHeight)
    {

        float centerX = (mazeWidth * cellSize) / 2f;
        float centerY = (mazeHeight * cellSize) / 2f;
        transform.position = new Vector3(centerX, centerY, -10f);


        float mazeWorldWidth = mazeWidth * cellSize;
        float mazeWorldHeight = mazeHeight * cellSize;

        float screenAspect = (float)Screen.width / Screen.height;
        float mazeAspect = mazeWorldWidth / mazeWorldHeight;

        if (mazeAspect > screenAspect)
        {

            cam.orthographicSize = (mazeWorldWidth / 2f) / screenAspect + padding;
        }
        else
        {

            cam.orthographicSize = mazeWorldHeight / 2f + padding;
        }
    }

}
