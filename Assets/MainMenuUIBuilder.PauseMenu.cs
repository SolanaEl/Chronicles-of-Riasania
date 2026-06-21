using UnityEngine;
using UnityEngine.UI;

public static partial class MainMenuUIBuilder
{
    public static BuiltPauseUI BuildGameplayPauseUI(RectTransform canvasRoot)
    {
        int layer = canvasRoot.gameObject.layer;
        BuiltPauseUI pauseUi = default;

        pauseUi.pauseUiRoot = CreateUIObject("PauseUI", canvasRoot, layer);
        RectTransform pauseRootRect = pauseUi.pauseUiRoot.GetComponent<RectTransform>();
        StretchFullScreen(pauseRootRect);

        Canvas pauseCanvas = pauseUi.pauseUiRoot.AddComponent<Canvas>();
        pauseCanvas.overrideSorting = true;
        pauseCanvas.sortingOrder = 200;
        pauseCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

        if (pauseUi.pauseUiRoot.GetComponent<GraphicRaycaster>() == null)
            pauseUi.pauseUiRoot.AddComponent<GraphicRaycaster>();

        pauseUi.pauseUiRoot.transform.SetAsLastSibling();

        Sprite pauseSprite = MenuSpriteLoader.LoadGameMenu("пауза1");
        Vector2 pauseBtnSize = pauseSprite != null
            ? pauseSprite.rect.size * PauseToggleScale
            : new Vector2(96f, 96f);
        pauseUi.pauseToggleButton = CreateSpriteButton(
            pauseUi.pauseUiRoot.transform,
            "PauseButton",
            pauseSprite,
            new Vector2(-28f, -28f),
            layer,
            pauseBtnSize);
        RectTransform pauseBtnRect = pauseUi.pauseToggleButton.GetComponent<RectTransform>();
        pauseBtnRect.anchorMin = new Vector2(1f, 1f);
        pauseBtnRect.anchorMax = new Vector2(1f, 1f);
        pauseBtnRect.pivot = new Vector2(1f, 1f);
        pauseBtnRect.anchoredPosition = new Vector2(-28f, -28f);

        pauseUi.pauseMenuRoot = CreateUIObject("PauseMenu", pauseUi.pauseUiRoot.transform, layer);
        StretchFullScreen(pauseUi.pauseMenuRoot.GetComponent<RectTransform>());
        pauseUi.pauseMenuRoot.SetActive(false);

        Image blocker = pauseUi.pauseMenuRoot.AddComponent<Image>();
        blocker.color = new Color(0f, 0f, 0f, 0f);
        blocker.raycastTarget = true;

        GameObject pausePanel = CreateUIObject("PausePanel", pauseUi.pauseMenuRoot.transform, layer);
        RectTransform panelRect = pausePanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;

        Sprite panelSprite = MenuSpriteLoader.Load("winmenuback");
        Vector2 panelSize = panelSprite != null
            ? panelSprite.rect.size * AchievementsPanelScale
            : new Vector2(1040f, 730f);
        panelRect.sizeDelta = panelSize;

        Image panelBg = pausePanel.AddComponent<Image>();
        panelBg.sprite = panelSprite;
        panelBg.preserveAspect = true;
        panelBg.type = Image.Type.Simple;
        panelBg.raycastTarget = true;

        GameObject buttonsColumn = CreateUIObject("PauseButtons", pausePanel.transform, layer);
        RectTransform columnRect = buttonsColumn.GetComponent<RectTransform>();
        columnRect.anchorMin = new Vector2(0.5f, 0.5f);
        columnRect.anchorMax = new Vector2(0.5f, 0.5f);
        columnRect.pivot = new Vector2(0.5f, 0.5f);
        columnRect.anchoredPosition = new Vector2(0f, -panelSize.y * 0.04f);
        columnRect.sizeDelta = new Vector2(panelSize.x * 0.75f, panelSize.y * 0.7f);

        VerticalLayoutGroup layout = buttonsColumn.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 10f;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        string[] pauseButtons =
        {
            "сохранить1",
            "достижения1",
            "настройки1",
            "управление1",
            "вменю1"
        };

        pauseUi.saveButton = CreatePauseMenuButton(buttonsColumn.transform, pauseButtons[0], layer);
        pauseUi.achievementsButton = CreatePauseMenuButton(buttonsColumn.transform, pauseButtons[1], layer);
        pauseUi.settingsButton = CreatePauseMenuButton(buttonsColumn.transform, pauseButtons[2], layer);
        pauseUi.controlsButton = CreatePauseMenuButton(buttonsColumn.transform, pauseButtons[3], layer);
        pauseUi.toMenuButton = CreatePauseMenuButton(buttonsColumn.transform, pauseButtons[4], layer);

        Sprite closeSprite = MenuSpriteLoader.Load("escape");
        Vector2 closeSize = closeSprite != null
            ? closeSprite.rect.size * 0.55f
            : new Vector2(74f, 74f);
        pauseUi.pausePanelCloseButton = CreateSpriteButton(
            pausePanel.transform,
            "CloseButton",
            closeSprite,
            MenuCloseButtonAnchoredPosition,
            layer,
            closeSize);
        pauseUi.pausePanelCloseButton.transform.SetAsLastSibling();

        pauseUi.overlays = BuildOverlaysOnly(pauseUi.pauseUiRoot.GetComponent<RectTransform>());

        return pauseUi;
    }

    static Button CreatePauseMenuButton(Transform parent, string spriteFile, int layer)
    {
        Sprite sprite = MenuSpriteLoader.LoadGameMenu(spriteFile);
        Vector2 size = sprite != null
            ? sprite.rect.size * PauseMenuButtonScale
            : new Vector2(520f, 72f);
        return CreateSpriteButton(parent, spriteFile, sprite, Vector2.zero, layer, size, true);
    }

    public static void ApplyMainMenuOverlayVisuals(Transform pauseUiRoot)
    {
        if (pauseUiRoot == null)
            return;

        Transform achievementsPanel = pauseUiRoot.Find("AchievementsMenu/AchievementsPanel");
        if (achievementsPanel != null)
        {
            SetLocalScale(achievementsPanel, MenuOverlayPanelScale);
            SetLocalScale(achievementsPanel, "book1", MenuBookButtonDisplayScale);
            SetLocalScale(achievementsPanel, "book2", MenuBookButtonDisplayScale);
            SetLocalScale(achievementsPanel, "book3", MenuBookButtonDisplayScale);
            SetCloseButtonPosition(achievementsPanel);

            Transform bookReader = achievementsPanel.Find("BookReader");
            if (bookReader != null)
            {
                SetLocalScale(bookReader, "BookPage", MenuBookPageDisplayScale);
                SetLocalScale(bookReader, "LeftArrow", MenuBookArrowDisplayScale);
                SetLocalScale(bookReader, "RightArrow", MenuBookArrowDisplayScale);
            }
        }

        Transform settingsPanel = pauseUiRoot.Find("SettingsMenu/SettingsPanel");
        if (settingsPanel != null)
        {
            SetLocalScale(settingsPanel, MenuOverlayPanelScale);
            SetLocalScale(settingsPanel, "SettingsTitle", MenuSettingsMusicLabelScale);
            SetLocalScale(settingsPanel, "MouseLabel", MenuSettingsMouseLabelScale);
            SetLocalScale(settingsPanel, "MusicLabel", MenuSettingsMusicLabelScale);
            SetLocalScale(settingsPanel, "MouseSensitivitySlider", MenuSettingsSliderScale);
            SetLocalScale(settingsPanel, "MusicVolumeSlider", MenuSettingsSliderScale);
            SetCloseButtonPosition(settingsPanel);
        }

        Transform controlsPanel = pauseUiRoot.Find("ControlsMenu/ControlsPanel");
        if (controlsPanel != null)
        {
            SetLocalScale(controlsPanel, MenuOverlayPanelScale);
            SetLocalScale(controlsPanel, "ControlsContent", MenuControlsContentDisplayScale);
            SetCloseButtonPosition(controlsPanel);
        }

        Transform pausePanel = pauseUiRoot.Find("PauseMenu/PausePanel");
        if (pausePanel != null)
            SetCloseButtonPosition(pausePanel);
    }
}
