using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Canvas))]
public class WorldSpaceCanvasBinder : MonoBehaviour
{
    void Awake()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null || canvas.renderMode != RenderMode.WorldSpace)
            return;

        Camera uiCamera = WorldUiCameraProvider.GetCamera();
        if (uiCamera != null)
            canvas.worldCamera = uiCamera;
    }
}

public static class WorldUiCameraProvider
{
    static Camera camera;

    public static void Register(Camera uiCamera)
    {
        camera = uiCamera;
    }

    public static Camera GetCamera()
    {
        return camera;
    }
}
