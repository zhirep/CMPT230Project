using UnityEngine;

public class MatchCanvasToCamera : MonoBehaviour
{
    public Canvas canvas;
    public Camera mainCamera;

    void Start()
    {
        AdjustCanvas();
    }

    void AdjustCanvas()
    {
        RectTransform canvasRect = canvas.GetComponent<RectTransform>();

        float cameraAspect = mainCamera.aspect;

        canvasRect.sizeDelta = new Vector2(10f * cameraAspect, 10f); // Adjust the 10f to fit your needs
    }
}