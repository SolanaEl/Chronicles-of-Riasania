using UnityEngine;
using UnityEngine.UI;

public static partial class WaveUpgradeUIBuilder
{
    public const int SortingOrder = 250;
    public static readonly Vector2 CardSize = new Vector2(340f, 340f);
    public const float CardSpacing = 120f;

    public struct BuiltUI
    {
        public GameObject root;
        public RawImage blurLayer;
        public Button leftButton;
        public Button rightButton;
        public Canvas canvas;
        public GraphicRaycaster raycaster;
    }

    public static BuiltUI Build(RectTransform canvasRoot)
    {
        BuiltUI built = default;

        Transform existing = canvasRoot.Find("WaveUpgradeUI");
        if (existing != null)
        {
            built.root = existing.gameObject;
            built.blurLayer = existing.Find("WaveUpgradeBlurLayer")?.GetComponent<RawImage>();
            built.leftButton = existing.Find("Cards/LeftCard")?.GetComponent<Button>();
            built.rightButton = existing.Find("Cards/RightCard")?.GetComponent<Button>();
            built.canvas = existing.GetComponent<Canvas>();
            built.raycaster = existing.GetComponent<GraphicRaycaster>();
            ConfigureExistingRoot(built.root);
            return built;
        }

        int layer = canvasRoot.gameObject.layer;

        GameObject root = CreateUiObject("WaveUpgradeUI", canvasRoot, layer);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        StretchFullScreen(rootRect);
        rootRect.localScale = Vector3.one;

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = SortingOrder;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GraphicRaycaster raycaster = root.AddComponent<GraphicRaycaster>();

        GameObject blurObject = CreateUiObject("WaveUpgradeBlurLayer", root.transform, layer);
        RawImage blurLayer = blurObject.AddComponent<RawImage>();
        StretchFullScreen(blurObject.GetComponent<RectTransform>());
        blurLayer.raycastTarget = false;
        blurLayer.color = new Color(0.25f, 0.25f, 0.25f, 1f);
        blurObject.AddComponent<WaveUpgradeBackdrop>();
        blurObject.SetActive(false);

        EnsureDarkOverlay(root.transform, layer);

        GameObject cardsRoot = CreateUiObject("Cards", root.transform, layer);
        StretchFullScreen(cardsRoot.GetComponent<RectTransform>());

        WaveUpgradeManager manager = WaveUpgradeManager.EnsureInstance();
        Button leftButton = CreateCardButton(
            "LeftCard",
            cardsRoot.transform,
            layer,
            new Vector2(-(CardSize.x + CardSpacing) * 0.5f, 0f));
        Button rightButton = CreateCardButton(
            "RightCard",
            cardsRoot.transform,
            layer,
            new Vector2((CardSize.x + CardSpacing) * 0.5f, 0f));

        root.SetActive(false);

        built.root = root;
        built.blurLayer = blurLayer;
        built.leftButton = leftButton;
        built.rightButton = rightButton;
        built.canvas = canvas;
        built.raycaster = raycaster;
        return built;
    }
}
