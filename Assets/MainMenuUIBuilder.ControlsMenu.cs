using UnityEngine;
using UnityEngine.UI;

public static partial class MainMenuUIBuilder
{
    static void BuildControlsMenu(RectTransform canvasRoot, ref BuiltUI ui)
    {
        int layer = canvasRoot.gameObject.layer;

        ui.controlsRoot = CreateUIObject("ControlsMenu", canvasRoot, layer);
        StretchFullScreen(ui.controlsRoot.GetComponent<RectTransform>());
        ui.controlsRoot.SetActive(false);

        Image blocker = ui.controlsRoot.AddComponent<Image>();
        blocker.color = new Color(0f, 0f, 0f, 0.12f);
        blocker.raycastTarget = true;

        ui.controlsPanel = CreateUIObject("ControlsPanel", ui.controlsRoot.transform, layer);
        RectTransform panelRect = ui.controlsPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;

        Sprite panelSprite = MenuSpriteLoader.Load("winmenuback");
        Vector2 panelSize = panelSprite != null
            ? panelSprite.rect.size * AchievementsPanelScale
            : new Vector2(1040f, 730f);
        panelRect.sizeDelta = panelSize;
        panelRect.localScale = Vector3.one * MenuOverlayPanelScale;

        Image panelBg = ui.controlsPanel.AddComponent<Image>();
        panelBg.sprite = panelSprite;
        panelBg.preserveAspect = true;
        panelBg.type = Image.Type.Simple;
        panelBg.raycastTarget = true;

        ui.controlsContentImage = CreateControlsContentImage(
            ui.controlsPanel.transform,
            panelSize,
            layer);

        Sprite closeSprite = MenuSpriteLoader.Load("escape");
        Vector2 closeSize = closeSprite != null
            ? closeSprite.rect.size * 0.55f
            : new Vector2(74f, 74f);
        ui.controlsCloseButton = CreateSpriteButton(
            ui.controlsPanel.transform,
            "CloseButton",
            closeSprite,
            MenuCloseButtonAnchoredPosition,
            layer,
            closeSize);
        ui.controlsCloseButton.transform.SetAsLastSibling();
    }

    static Image CreateControlsContentImage(Transform panel, Vector2 panelSize, int layer)
    {
        Sprite sprite = MenuSpriteLoader.LoadControlsContent();
        Vector2 maxSize = new Vector2(panelSize.x * 0.88f, panelSize.y * 0.62f);
        Vector2 contentSize = sprite != null
            ? FitSpriteSize(sprite.rect.size, maxSize)
            : maxSize;

        GameObject obj = CreateUIObject("ControlsContent", panel, layer);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -panelSize.y * 0.03f);
        rect.sizeDelta = contentSize;
        rect.localScale = Vector3.one * MenuControlsContentDisplayScale;

        Image image = obj.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.type = Image.Type.Simple;
        return image;
    }
}
