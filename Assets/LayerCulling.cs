using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(Camera))]
public class LayerCulling : MonoBehaviour
{
    const string PixelationShaderName = "Hidden/Chronicles/DistancePixelation";

    [Header("Layer Distance Culling")]
    [Tooltip("Выключено = объекты не обрываются резко. Скрытие через туман и пикселизацию.")]
    public bool enableLayerDistanceCulling = false;
    public float smallObjectDistance = 35f;
    public float largeObjectDistance = 90f;

    [Header("Fog")]
    public bool enableFog = true;
    public Color fogColor = new Color(0.31f, 0.34f, 0.62f, 1f);
    public FogMode fogMode = FogMode.ExponentialSquared;
    [Tooltip("Плотность для Exponential / ExponentialSquared.")]
    [Range(0f, 0.15f)]
    public float fogDensity = 0.038f;
    public float linearFogStart = 12f;
    public float linearFogEnd = 55f;

    [Header("Distance Pixelation")]
    public bool enablePixelation = true;
    public float pixelationNear = 22f;
    public float pixelationFar = 78f;
    public float minBlockSize = 1f;
    public float maxBlockSize = 10f;
    [Range(0f, 1f)]
    public float pixelBlur = 0.35f;

    [Header("Camera")]
    public float farClipPlane = 130f;
    [Tooltip("Слой world-space UI (HP bar врага). Не попадает под пикселизацию.")]
    public int worldUiLayer = 5;

    Camera worldUiCamera;
    int savedMainCullingMask;
    Material pixelationMaterial;

    void Awake()
    {
        ApplyFogSettings();
        ApplyCameraSettings();
        SetupWorldUiOverlayCamera();
    }

    void OnEnable()
    {
        ApplyFogSettings();
        ApplyCameraSettings();
    }

    void OnValidate()
    {
        if (!Application.isPlaying)
            return;

        ApplyFogSettings();
        ApplyCameraSettings();
    }

    void Start()
    {
        ApplyLayerCullDistances();
        BindWorldSpaceCanvases();
    }

    public void ApplyFogSettings()
    {
        RenderSettings.fog = enableFog;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = fogMode;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.fogStartDistance = linearFogStart;
        RenderSettings.fogEndDistance = linearFogEnd;
    }

    void ApplyCameraSettings()
    {
        Camera cam = GetComponent<Camera>();
        if (cam == null)
            return;

        if (farClipPlane > cam.nearClipPlane)
            cam.farClipPlane = farClipPlane;

        cam.depthTextureMode |= DepthTextureMode.Depth;
    }

    void SetupWorldUiOverlayCamera()
    {
        Camera main = GetComponent<Camera>();
        if (main == null)
            return;

        int uiMask = 1 << worldUiLayer;
        savedMainCullingMask = main.cullingMask;
        main.cullingMask = savedMainCullingMask & ~uiMask;

        Transform existing = transform.Find("WorldUiCamera");
        if (existing != null)
            worldUiCamera = existing.GetComponent<Camera>();

        if (worldUiCamera == null)
        {
            GameObject cameraObject = new GameObject("WorldUiCamera");
            cameraObject.transform.SetParent(transform, false);
            worldUiCamera = cameraObject.AddComponent<Camera>();
        }

        worldUiCamera.CopyFrom(main);
        worldUiCamera.clearFlags = CameraClearFlags.Depth;
        worldUiCamera.cullingMask = uiMask;
        worldUiCamera.depth = main.depth + 1f;
        worldUiCamera.useOcclusionCulling = false;
        worldUiCamera.allowHDR = main.allowHDR;
        worldUiCamera.allowMSAA = main.allowMSAA;

        AudioListener listener = worldUiCamera.GetComponent<AudioListener>();
        if (listener != null)
            Destroy(listener);

        WorldUiCameraProvider.Register(worldUiCamera);
    }

    void BindWorldSpaceCanvases()
    {
        Canvas[] canvases = FindObjectsOfType<Canvas>(true);
        foreach (Canvas canvas in canvases)
            BindWorldSpaceCanvas(canvas);
    }

    static void BindWorldSpaceCanvas(Canvas canvas)
    {
        if (canvas == null || canvas.renderMode != RenderMode.WorldSpace)
            return;

        Camera uiCamera = WorldUiCameraProvider.GetCamera();
        if (uiCamera != null)
            canvas.worldCamera = uiCamera;

        if (canvas.GetComponent<WorldSpaceCanvasBinder>() == null)
            canvas.gameObject.AddComponent<WorldSpaceCanvasBinder>();
    }

    void ApplyLayerCullDistances()
    {
        Camera cam = GetComponent<Camera>();
        if (cam == null)
            return;

        cam.layerCullSpherical = true;

        if (!enableLayerDistanceCulling)
            return;

        float[] distances = new float[32];
        distances[8] = smallObjectDistance;
        distances[9] = largeObjectDistance;
        cam.layerCullDistances = distances;
    }

    void EnsurePixelationMaterial()
    {
        if (pixelationMaterial != null)
            return;

        Shader shader = Shader.Find(PixelationShaderName);
        if (shader == null)
        {
            Debug.LogWarning("Шейдер DistancePixelation не найден.");
            return;
        }

        pixelationMaterial = new Material(shader);
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (!enablePixelation)
        {
            Graphics.Blit(source, destination);
            return;
        }

        EnsurePixelationMaterial();
        if (pixelationMaterial == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        pixelationMaterial.SetFloat("_PixelNear", pixelationNear);
        pixelationMaterial.SetFloat("_PixelFar", pixelationFar);
        pixelationMaterial.SetFloat("_MinBlockSize", minBlockSize);
        pixelationMaterial.SetFloat("_MaxBlockSize", maxBlockSize);
        pixelationMaterial.SetFloat("_PixelBlur", pixelBlur);
        Graphics.Blit(source, destination, pixelationMaterial);
    }

    void OnDestroy()
    {
        Camera main = GetComponent<Camera>();
        if (main != null && savedMainCullingMask != 0)
            main.cullingMask = savedMainCullingMask;

        if (pixelationMaterial != null)
            Destroy(pixelationMaterial);
    }
}
