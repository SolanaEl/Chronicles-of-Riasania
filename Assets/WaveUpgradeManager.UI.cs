using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class WaveUpgradeManager
{
    void ShowUi()
    {
        FixGameplayCanvas();
        DetachUiFromScaledCanvas();
        EnsureEventSystem();

        if (uiRoot != null)
        {
            RectTransform rootRect = uiRoot.transform as RectTransform;
            if (rootRect != null)
            {
                rootRect.localScale = Vector3.one;
                WaveUpgradeUIBuilder.StretchFullScreenPublic(rootRect);
            }
        }

        if (leftButton != null)
            leftButton.interactable = true;
        if (rightButton != null)
            rightButton.interactable = true;

        if (upgradeRaycaster != null)
            upgradeRaycaster.enabled = true;

        if (upgradeCanvas != null)
        {
            upgradeCanvas.enabled = true;
            upgradeCanvas.overrideSorting = true;
            upgradeCanvas.sortingOrder = WaveUpgradeUIBuilder.SortingOrder;
        }

        if (uiRoot != null)
        {
            uiRoot.transform.SetAsLastSibling();
            uiRoot.SetActive(true);
        }

        Canvas.ForceUpdateCanvases();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (EventSystem.current != null)
            EventSystem.current.enabled = true;
    }

    void HideUi()
    {
        if (uiRoot != null)
            uiRoot.SetActive(false);

        if (blurLayer != null)
            blurLayer.gameObject.SetActive(false);

        ReparentUiToGameplayCanvas();
    }

    void DetachUiFromScaledCanvas()
    {
        if (uiRoot == null)
            return;

        if (uiRoot.transform.parent == null)
            return;

        uiRoot.transform.SetParent(null, false);
    }

    void ReparentUiToGameplayCanvas()
    {
        if (uiRoot == null || gameplayCanvasRoot == null)
            return;

        if (uiRoot.transform.parent == gameplayCanvasRoot)
            return;

        uiRoot.transform.SetParent(gameplayCanvasRoot, false);
        uiRoot.transform.SetAsLastSibling();
    }

    void EnsureUi()
    {
        if (uiBound && uiRoot != null && leftButton != null && rightButton != null)
            return;

        gameplayCanvas = FindGameplayCanvas();
        if (gameplayCanvas == null)
            return;

        gameplayCanvasRoot = gameplayCanvas.transform;

        Transform existing = gameplayCanvasRoot.Find("WaveUpgradeUI");
        if (existing != null)
        {
            RemoveLegacyManagerFromUiRoot(existing.gameObject);
            BindExistingUi(existing);
            uiBound = true;
            return;
        }

        WaveUpgradeUIBuilder.BuiltUI built = WaveUpgradeUIBuilder.Build(gameplayCanvas.GetComponent<RectTransform>());
        BindBuiltUi(built);
        uiBound = true;
    }

    void BindExistingUi(Transform upgradeRoot)
    {
        uiRoot = upgradeRoot.gameObject;
        WaveUpgradeUIBuilder.ConfigureExistingRoot(upgradeRoot.gameObject);
        blurLayer = upgradeRoot.Find("WaveUpgradeBlurLayer")?.GetComponent<RawImage>();
        leftButton = upgradeRoot.Find("Cards/LeftCard")?.GetComponent<Button>();
        rightButton = upgradeRoot.Find("Cards/RightCard")?.GetComponent<Button>();
        upgradeCanvas = upgradeRoot.GetComponent<Canvas>();
        upgradeRaycaster = upgradeRoot.GetComponent<GraphicRaycaster>();
        CacheBackdropFromHierarchy();
    }

    void BindBuiltUi(WaveUpgradeUIBuilder.BuiltUI built)
    {
        uiRoot = built.root;
        blurLayer = built.blurLayer;
        leftButton = built.leftButton;
        rightButton = built.rightButton;
        upgradeCanvas = built.canvas;
        upgradeRaycaster = built.raycaster;
    }

    static void RemoveLegacyManagerFromUiRoot(GameObject upgradeRoot)
    {
        WaveUpgradeManager legacy = upgradeRoot.GetComponent<WaveUpgradeManager>();
        if (legacy == null)
            return;

#if UNITY_EDITOR
        if (!Application.isPlaying)
            DestroyImmediate(legacy);
        else
#endif
            Destroy(legacy);
    }

    static Canvas FindGameplayCanvas()
    {
        GameObject canvasObject = GameObject.Find("Canvas");
        if (canvasObject != null)
        {
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            if (canvas != null)
                return canvas;
        }

        Canvas[] canvases = FindObjectsOfType<Canvas>();
        return canvases.Length > 0 ? canvases[0] : null;
    }

    void FixGameplayCanvas()
    {
        if (gameplayCanvas == null)
            gameplayCanvas = FindGameplayCanvas();

        if (gameplayCanvas == null)
            return;

        RectTransform canvasRect = gameplayCanvas.GetComponent<RectTransform>();
        if (canvasRect != null && canvasRect.localScale == Vector3.zero)
            canvasRect.localScale = Vector3.one;

        gameplayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        gameplayCanvas.worldCamera = null;
    }

    static void EnsureEventSystem()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.enabled = true;
            return;
        }

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }
}
