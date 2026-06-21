using UnityEngine;
using UnityEngine.UI;

public static partial class WaveUpgradeUIBuilder
{
    public static void ConfigureExistingRoot(GameObject root)
    {
        if (root == null)
            return;

        RemoveManagerFromUiRoot(root);

        RectTransform rootRect = root.GetComponent<RectTransform>();
        if (rootRect != null)
        {
            StretchFullScreen(rootRect);
            rootRect.localScale = Vector3.one;
        }

        Canvas canvas = root.GetComponent<Canvas>();
        if (canvas == null)
            canvas = root.AddComponent<Canvas>();

        canvas.overrideSorting = true;
        canvas.sortingOrder = SortingOrder;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        if (root.GetComponent<CanvasScaler>() == null)
        {
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        if (root.GetComponent<GraphicRaycaster>() == null)
            root.AddComponent<GraphicRaycaster>();

        EnsureDarkOverlay(root.transform, root.layer);
        EnsureBackdropSettings(root.transform);
    }

    static void EnsureBackdropSettings(Transform upgradeRoot)
    {
        Transform blur = upgradeRoot.Find("WaveUpgradeBlurLayer");
        if (blur != null && blur.GetComponent<WaveUpgradeBackdrop>() == null)
            blur.gameObject.AddComponent<WaveUpgradeBackdrop>();

        Transform overlay = upgradeRoot.Find("WaveUpgradeDarkOverlay");
        if (overlay != null && overlay.GetComponent<WaveUpgradeDarkOverlay>() == null)
            overlay.gameObject.AddComponent<WaveUpgradeDarkOverlay>();
    }

    public static Image EnsureDarkOverlay(Transform upgradeRoot, int layer)
    {
        if (upgradeRoot == null)
            return null;

        Transform existing = upgradeRoot.Find("WaveUpgradeDarkOverlay");
        if (existing != null)
            return existing.GetComponent<Image>();

        GameObject overlayObject = CreateUiObject("WaveUpgradeDarkOverlay", upgradeRoot, layer);
        Image overlay = overlayObject.AddComponent<Image>();
        StretchFullScreen(overlayObject.GetComponent<RectTransform>());
        overlay.color = new Color(0f, 0f, 0f, 0.45f);
        overlay.raycastTarget = false;

        Transform cards = upgradeRoot.Find("Cards");
        if (cards != null)
            overlayObject.transform.SetSiblingIndex(cards.GetSiblingIndex());
        else
            overlayObject.transform.SetAsLastSibling();

        overlayObject.AddComponent<WaveUpgradeDarkOverlay>();
        return overlay;
    }

    public static void RemoveManagerFromUiRoot(GameObject root)
    {
        WaveUpgradeManager legacy = root.GetComponent<WaveUpgradeManager>();
        if (legacy == null)
            return;

#if UNITY_EDITOR
        if (!Application.isPlaying)
            Object.DestroyImmediate(legacy);
        else
#endif
            Object.Destroy(legacy);
    }
}
