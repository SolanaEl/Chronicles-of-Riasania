using UnityEngine;
using UnityEngine.UI;

public partial class WaveUpgradeManager
{
    void CaptureBackdrop()
    {
        if (blurLayer == null)
            return;

        ReleaseCapture();

        Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        if (screenshot == null)
            return;

        capturedScreenshot = PauseScreenBlur.Blur(screenshot, blurAmount, blurPasses);
        if (capturedScreenshot != screenshot)
            Destroy(screenshot);

        blurLayer.texture = capturedScreenshot;
        ApplyBackdropTint();
        blurLayer.uvRect = new Rect(0f, 0f, 1f, 1f);
        blurLayer.gameObject.SetActive(true);
    }

    void CacheBackdropFromHierarchy()
    {
        if (blurLayer == null)
            return;

        WaveUpgradeBackdrop backdrop = blurLayer.GetComponent<WaveUpgradeBackdrop>();
        cachedBackdropTint = backdrop != null ? backdrop.BlurTint : blurLayer.color;
    }

    void ApplyBackdropTint()
    {
        if (blurLayer == null)
            return;

        Color tint = cachedBackdropTint;
        tint.a = Mathf.Max(tint.a, 1f);
        blurLayer.color = tint;
    }

    void ReleaseCapture()
    {
        if (capturedScreenshot == null)
            return;

        Destroy(capturedScreenshot);
        capturedScreenshot = null;
    }
}
