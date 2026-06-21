using UnityEngine;
using UnityEngine.UI;

public static partial class MainMenuUIBuilder
{
    static void BuildSettingsMenu(RectTransform canvasRoot, ref BuiltUI ui)
    {
        int layer = canvasRoot.gameObject.layer;

        ui.settingsRoot = CreateUIObject("SettingsMenu", canvasRoot, layer);
        StretchFullScreen(ui.settingsRoot.GetComponent<RectTransform>());
        ui.settingsRoot.SetActive(false);

        Image blocker = ui.settingsRoot.AddComponent<Image>();
        blocker.color = new Color(0f, 0f, 0f, 0.12f);
        blocker.raycastTarget = true;

        ui.settingsPanel = CreateUIObject("SettingsPanel", ui.settingsRoot.transform, layer);
        RectTransform panelRect = ui.settingsPanel.GetComponent<RectTransform>();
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

        Image panelBg = ui.settingsPanel.AddComponent<Image>();
        panelBg.sprite = panelSprite;
        panelBg.preserveAspect = true;
        panelBg.type = Image.Type.Simple;
        panelBg.raycastTarget = true;

        ui.settingsPanelController = ui.settingsPanel.AddComponent<SettingsPanelController>();

        CreateSettingsLabel(
            ui.settingsPanel.transform,
            "SettingsTitle",
            "настройканастроек",
            new Vector2(0f, panelSize.y * 0.28f),
            new Vector2(panelSize.x * 0.72f, panelSize.y * 0.14f),
            layer,
            MenuSettingsMusicLabelScale);

        CreateSettingsLabel(
            ui.settingsPanel.transform,
            "MouseLabel",
            "чувствительность",
            new Vector2(0f, panelSize.y * 0.1f),
            new Vector2(panelSize.x * 0.7f, panelSize.y * 0.08f),
            layer,
            MenuSettingsMouseLabelScale);

        Vector2 trackSize = GetSettingsTrackSize();
        Slider mouseSlider = CreateSettingsSlider(
            ui.settingsPanel.transform,
            "MouseSensitivitySlider",
            new Vector2(0f, panelSize.y * 0.02f),
            trackSize,
            layer,
            GameSettings.MouseSensitivityNormalized);

        CreateSettingsLabel(
            ui.settingsPanel.transform,
            "MusicLabel",
            "музыка",
            new Vector2(0f, -panelSize.y * 0.1f),
            new Vector2(panelSize.x * 0.45f, panelSize.y * 0.08f),
            layer,
            MenuSettingsMusicLabelScale);

        Slider musicSlider = CreateSettingsSlider(
            ui.settingsPanel.transform,
            "MusicVolumeSlider",
            new Vector2(0f, -panelSize.y * 0.18f),
            trackSize,
            layer,
            GameSettings.MusicVolumeNormalized);

        ui.settingsPanelController.Configure(mouseSlider, musicSlider);

        Sprite closeSprite = MenuSpriteLoader.Load("escape");
        Vector2 closeSize = closeSprite != null
            ? closeSprite.rect.size * 0.55f
            : new Vector2(74f, 74f);
        ui.settingsCloseButton = CreateSpriteButton(
            ui.settingsPanel.transform,
            "CloseButton",
            closeSprite,
            MenuCloseButtonAnchoredPosition,
            layer,
            closeSize);
        ui.settingsCloseButton.transform.SetAsLastSibling();
    }

    static Vector2 GetSettingsTrackSize()
    {
        Sprite trackSprite = MenuSpriteLoader.LoadSettings("полоска");
        if (trackSprite == null)
            return new Vector2(520f, 24f);

        return trackSprite.rect.size;
    }

    static Image CreateSettingsLabel(
        Transform parent,
        string objectName,
        string spriteFile,
        Vector2 anchoredPosition,
        Vector2 size,
        int layer,
        float displayScale = 1f)
    {
        Sprite sprite = MenuSpriteLoader.LoadSettings(spriteFile);
        GameObject obj = CreateUIObject(objectName, parent, layer);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sprite != null ? sprite.rect.size : size;
        rect.localScale = Vector3.one * displayScale;

        Image image = obj.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.type = Image.Type.Simple;
        return image;
    }

    static Slider CreateSettingsSlider(
        Transform parent,
        string sliderName,
        Vector2 anchoredPosition,
        Vector2 trackSize,
        int layer,
        float initialValue)
    {
        Sprite trackSprite = MenuSpriteLoader.LoadSettings("полоска");
        Sprite handleSprite = MenuSpriteLoader.LoadSettings("ползунок");
        Vector2 handleSize = handleSprite != null
            ? handleSprite.rect.size
            : new Vector2(36f, 36f);

        GameObject sliderRoot = CreateUIObject(sliderName, parent, layer);
        RectTransform sliderRect = sliderRoot.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.pivot = new Vector2(0.5f, 0.5f);
        sliderRect.anchoredPosition = anchoredPosition;
        sliderRect.sizeDelta = trackSize;
        sliderRect.localScale = Vector3.one * MenuSettingsSliderScale;

        GameObject background = CreateUIObject("Background", sliderRoot.transform, layer);
        RectTransform bgRect = background.GetComponent<RectTransform>();
        StretchFullScreen(bgRect);
        Image bgImage = background.AddComponent<Image>();
        bgImage.sprite = trackSprite;
        bgImage.type = Image.Type.Simple;
        bgImage.preserveAspect = false;
        bgImage.raycastTarget = true;

        GameObject slideArea = CreateUIObject("Handle Slide Area", sliderRoot.transform, layer);
        RectTransform areaRect = slideArea.GetComponent<RectTransform>();
        areaRect.anchorMin = Vector2.zero;
        areaRect.anchorMax = Vector2.one;
        float horizontalPad = handleSize.x * 0.5f;
        areaRect.offsetMin = new Vector2(horizontalPad, 0f);
        areaRect.offsetMax = new Vector2(-horizontalPad, 0f);

        GameObject handle = CreateUIObject("Handle", slideArea.transform, layer);
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = handleSize;
        handleRect.anchorMin = new Vector2(0f, 0.5f);
        handleRect.anchorMax = new Vector2(0f, 0.5f);
        handleRect.pivot = new Vector2(0.5f, 0.5f);
        handleRect.anchoredPosition = Vector2.zero;
        Image handleImage = handle.AddComponent<Image>();
        handleImage.sprite = handleSprite;
        handleImage.raycastTarget = true;
        handleImage.preserveAspect = true;

        Slider slider = sliderRoot.AddComponent<Slider>();
        slider.fillRect = null;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.value = initialValue;
        slider.transition = Selectable.Transition.None;

        return slider;
    }
}
