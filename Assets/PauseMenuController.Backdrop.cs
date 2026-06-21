using UnityEngine;
using UnityEngine.UI;

public partial class PauseMenuController
{
    void CapturePauseBackdrop()
    {
        EnsurePauseBlurLayer();
        if (pauseBlurLayer == null)
            return;

        int width = Screen.width;
        int height = Screen.height;
        if (width <= 0 || height <= 0)
            return;

        ReleaseCapture();
        Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        if (screenshot == null)
        {
            Debug.LogWarning("Не удалось сделать снимок экрана.");
            return;
        }

        capturedScreenshot = PauseScreenBlur.Blur(screenshot, blurAmount, blurPasses);
        if (capturedScreenshot != screenshot)
            Destroy(screenshot);

        pauseBlurLayer.texture = capturedScreenshot;
        ApplyPauseBackdropTint();
        pauseBlurLayer.uvRect = new Rect(0f, 0f, 1f, 1f);
        Canvas.ForceUpdateCanvases();
    }

    void CacheBackdropTintFromHierarchy()
    {
        EnsurePauseBlurLayer();
        if (pauseBlurLayer == null)
            return;

        pauseBackdropTint = pauseBlurLayer.color;
    }

    void ApplyPauseBackdropTint()
    {
        if (pauseBlurLayer == null)
            return;

        Color tint = pauseBackdropTint;
        tint.a = Mathf.Max(tint.a, 1f);
        pauseBlurLayer.color = tint;
    }

    void EnsurePauseBlurLayer()
    {
        gameplayCanvas = FindGameplayCanvas();
        if (gameplayCanvas == null)
            return;

        FixGameplayCanvas();

        Transform canvasRoot = gameplayCanvas.transform;
        Transform existing = canvasRoot.Find("PauseBlurLayer");
        if (existing != null)
        {
            pauseBlurLayer = existing.GetComponent<RawImage>();
            if (pauseBlurLayer == null)
                pauseBlurLayer = existing.gameObject.AddComponent<RawImage>();
        }
        else
        {
            int layer = gameplayCanvas.gameObject.layer;
            GameObject blurObject = new GameObject(
                "PauseBlurLayer",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(RawImage));

            blurObject.layer = layer;
            blurObject.transform.SetParent(canvasRoot, false);
            pauseBlurLayer = blurObject.GetComponent<RawImage>();
        }

        StretchFullScreen(pauseBlurLayer.rectTransform);
        ApplyPauseBackdropTint();
        pauseBlurLayer.raycastTarget = false;
        pauseBlurLayer.uvRect = new Rect(0f, 0f, 1f, 1f);
        pauseBlurLayer.gameObject.SetActive(false);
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

    void ShowPauseBlurLayer()
    {
        EnsurePauseBlurLayer();
        if (pauseBlurLayer == null)
            return;

        Transform pauseUi = pauseUiRootTransform != null ? pauseUiRootTransform : gameplayCanvas?.transform.Find("PauseUI");
        pauseBlurLayer.transform.SetParent(gameplayCanvas.transform, false);
        StretchFullScreen(pauseBlurLayer.rectTransform);

        if (pauseUi != null)
        {
            int pauseIndex = pauseUi.GetSiblingIndex();
            pauseBlurLayer.transform.SetSiblingIndex(pauseIndex);
            pauseUi.SetAsLastSibling();
        }
        else
        {
            pauseBlurLayer.transform.SetAsFirstSibling();
        }

        pauseBlurLayer.gameObject.SetActive(true);
    }

    void HidePauseBlurLayer()
    {
        if (pauseBlurLayer != null)
            pauseBlurLayer.gameObject.SetActive(false);
    }

    static void StretchFullScreen(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    void ReleaseCapture()
    {
        if (pauseBlurLayer != null)
            pauseBlurLayer.texture = null;

        if (capturedScreenshot != null)
        {
            Destroy(capturedScreenshot);
            capturedScreenshot = null;
        }
    }
}
