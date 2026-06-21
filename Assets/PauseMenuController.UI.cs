using UnityEngine;
using UnityEngine.UI;

public partial class PauseMenuController
{
    void EnsurePauseUi()
    {
        Canvas canvas = FindGameplayCanvas();
        if (canvas == null)
        {
            Debug.LogWarning("Canvas не найден.");
            return;
        }

        RectTransform canvasRoot = canvas.GetComponent<RectTransform>();
        Transform existing = canvasRoot.Find("PauseUI");
        if (existing != null)
        {
            BindBuiltUi(existing);
            return;
        }

        MainMenuUIBuilder.BuiltPauseUI built = MainMenuUIBuilder.BuildGameplayPauseUI(canvasRoot);
        BindBuiltUi(built.pauseUiRoot.transform, built);
    }

    void BindBuiltUi(Transform pauseUiRoot, MainMenuUIBuilder.BuiltPauseUI built = default)
    {
        pauseUiRootTransform = pauseUiRoot;

        if (built.pauseUiRoot != null)
        {
            pauseToggleButton = built.pauseToggleButton;
            pauseMenuRoot = built.pauseMenuRoot;
            pausePanelCloseButton = built.pausePanelCloseButton;
            saveButton = built.saveButton;
            achievementsButton = built.achievementsButton;
            settingsButton = built.settingsButton;
            controlsButton = built.controlsButton;
            toMenuButton = built.toMenuButton;
        }
        else
        {
            pauseToggleButton = pauseUiRoot.Find("PauseButton")?.GetComponent<Button>();
            pauseMenuRoot = pauseUiRoot.Find("PauseMenu")?.gameObject;

            Transform pausePanel = pauseUiRoot.Find("PauseMenu/PausePanel");
            if (pausePanel != null)
            {
                pausePanelCloseButton = pausePanel.Find("CloseButton")?.GetComponent<Button>();
                Transform buttons = pausePanel.Find("PauseButtons");
                if (buttons != null)
                {
                    saveButton = buttons.Find("сохранить1")?.GetComponent<Button>();
                    achievementsButton = buttons.Find("достижения1")?.GetComponent<Button>();
                    settingsButton = buttons.Find("настройки1")?.GetComponent<Button>();
                    controlsButton = buttons.Find("управление1")?.GetComponent<Button>();
                    toMenuButton = buttons.Find("вменю1")?.GetComponent<Button>();
                }
            }
        }

        EnsurePauseBlurLayer();
        Transform nestedBackdrop = pauseUiRoot.Find("PauseBlurBackdrop");
        if (nestedBackdrop != null)
            nestedBackdrop.gameObject.SetActive(false);

        CacheBackdropTintFromHierarchy();

        menuScreens = pauseUiRoot.GetComponent<MenuScreensController>();
        if (menuScreens == null)
            menuScreens = pauseUiRoot.gameObject.AddComponent<MenuScreensController>();

        MainMenuUIBuilder.BuiltUI overlays = built.overlays;
        ResolveOverlayReferences(ref overlays, pauseUiRoot);
        MainMenuUIBuilder.ApplyMainMenuOverlayVisuals(pauseUiRoot);

        menuScreens.Configure(
            overlays,
            null,
            HidePausePanelButtons,
            ShowPausePanelButtons);

        FixPauseCanvasMode();
        WireButtons();

        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(false);

        if (pauseBlurLayer != null)
            pauseBlurLayer.gameObject.SetActive(false);

        if (pauseToggleButton != null)
        {
            pauseToggleButton.gameObject.SetActive(true);
            pauseToggleButton.transform.SetAsLastSibling();
        }

        DisablePauseDimOverlay();
        MakePauseMenuBlockerTransparent();
    }

    static Canvas FindGameplayCanvas()
    {
        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj != null)
        {
            Canvas canvas = canvasObj.GetComponent<Canvas>();
            if (canvas != null)
                return canvas;
        }

        Canvas[] canvases = FindObjectsOfType<Canvas>();
        foreach (Canvas canvas in canvases)
        {
            if (canvas != null && canvas.gameObject.name == "Canvas")
                return canvas;
        }

        return canvases.Length > 0 ? canvases[0] : null;
    }

    public void PrepareForGameOverScreen()
    {
        FixGameplayCanvas();

        if (pauseToggleButton != null)
            pauseToggleButton.gameObject.SetActive(false);

        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(false);

        if (pauseUiRootTransform != null)
        {
            GraphicRaycaster pauseRaycaster = pauseUiRootTransform.GetComponent<GraphicRaycaster>();
            if (pauseRaycaster != null)
                pauseRaycaster.enabled = false;
        }

        GameSettings.EnsureMenuInputReady();
    }

    void SetGameplayHudVisible(bool visible)
    {
        Canvas canvas = FindGameplayCanvas();
        if (canvas == null)
            return;

        if (!visible)
        {
            hiddenHudRoots.Clear();
            foreach (Transform child in canvas.transform)
            {
                if (child.name == "PauseUI" || child.name == "PauseBlurLayer")
                    continue;

                if (!child.gameObject.activeSelf)
                    continue;

                hiddenHudRoots.Add(child);
                child.gameObject.SetActive(false);
            }

            return;
        }

        foreach (Transform child in hiddenHudRoots)
        {
            if (child != null)
                child.gameObject.SetActive(true);
        }

        hiddenHudRoots.Clear();
    }

    void DisablePauseDimOverlay()
    {
        if (pauseUiRootTransform == null)
            return;

        Transform dim = pauseUiRootTransform.Find("PauseDimOverlay");
        if (dim != null)
            dim.gameObject.SetActive(false);
    }

    void MakePauseMenuBlockerTransparent()
    {
        if (pauseMenuRoot == null)
            return;

        Image blocker = pauseMenuRoot.GetComponent<Image>();
        if (blocker == null)
            return;

        Color color = blocker.color;
        color.a = 0f;
        blocker.color = color;
    }

    void FixPauseCanvasMode()
    {
        Transform pauseUi = pauseUiRootTransform;
        if (pauseUi == null)
            pauseUi = GameObject.Find("PauseUI")?.transform;
        if (pauseUi == null)
            return;

        GraphicRaycaster nestedRaycaster = pauseUi.GetComponent<GraphicRaycaster>();
        if (nestedRaycaster != null)
            Destroy(nestedRaycaster);

        Canvas nestedCanvas = pauseUi.GetComponent<Canvas>();
        if (nestedCanvas != null)
            Destroy(nestedCanvas);

        pauseUi.SetAsLastSibling();
    }

    static void ResolveOverlayReferences(ref MainMenuUIBuilder.BuiltUI overlays, Transform pauseUiRoot)
    {
        if (overlays.settingsRoot == null)
            overlays.settingsRoot = pauseUiRoot.Find("SettingsMenu")?.gameObject;

        if (overlays.settingsPanel == null && overlays.settingsRoot != null)
            overlays.settingsPanel = overlays.settingsRoot.transform.Find("SettingsPanel")?.gameObject;

        if (overlays.settingsCloseButton == null && overlays.settingsPanel != null)
            overlays.settingsCloseButton = overlays.settingsPanel.transform.Find("CloseButton")?.GetComponent<Button>();

        if (overlays.settingsPanelController == null && overlays.settingsPanel != null)
            overlays.settingsPanelController = overlays.settingsPanel.GetComponent<SettingsPanelController>();

        if (overlays.controlsRoot == null)
            overlays.controlsRoot = pauseUiRoot.Find("ControlsMenu")?.gameObject;

        if (overlays.controlsPanel == null && overlays.controlsRoot != null)
            overlays.controlsPanel = overlays.controlsRoot.transform.Find("ControlsPanel")?.gameObject;

        if (overlays.controlsCloseButton == null && overlays.controlsPanel != null)
            overlays.controlsCloseButton = overlays.controlsPanel.transform.Find("CloseButton")?.GetComponent<Button>();

        if (overlays.controlsContentImage == null && overlays.controlsPanel != null)
            overlays.controlsContentImage = overlays.controlsPanel.transform.Find("ControlsContent")?.GetComponent<Image>();

        if (overlays.achievementsRoot == null)
            overlays.achievementsRoot = pauseUiRoot.Find("AchievementsMenu")?.gameObject;

        if (overlays.achievementsPanel == null && overlays.achievementsRoot != null)
            overlays.achievementsPanel = overlays.achievementsRoot.transform.Find("AchievementsPanel")?.gameObject;

        if (overlays.bookReaderRoot == null && overlays.achievementsPanel != null)
            overlays.bookReaderRoot = overlays.achievementsPanel.transform.Find("BookReader")?.gameObject;

        if (overlays.closeButton == null && overlays.achievementsPanel != null)
            overlays.closeButton = overlays.achievementsPanel.transform.Find("CloseButton")?.GetComponent<Button>();

        if (overlays.leftArrowButton == null && overlays.bookReaderRoot != null)
            overlays.leftArrowButton = overlays.bookReaderRoot.transform.Find("LeftArrow")?.GetComponent<Button>();

        if (overlays.rightArrowButton == null && overlays.bookReaderRoot != null)
            overlays.rightArrowButton = overlays.bookReaderRoot.transform.Find("RightArrow")?.GetComponent<Button>();

        if (overlays.bookTitleImage == null && overlays.bookReaderRoot != null)
            overlays.bookTitleImage = overlays.bookReaderRoot.transform.Find("BookTitle")?.GetComponent<Image>();

        if (overlays.bookPageImage == null && overlays.bookReaderRoot != null)
            overlays.bookPageImage = overlays.bookReaderRoot.transform.Find("BookPage")?.GetComponent<Image>();

        if ((overlays.bookButtons == null || overlays.bookButtons.Length == 0) && overlays.achievementsPanel != null)
        {
            overlays.bookButtons = new[]
            {
                overlays.achievementsPanel.transform.Find("book1")?.GetComponent<Button>(),
                overlays.achievementsPanel.transform.Find("book2")?.GetComponent<Button>(),
                overlays.achievementsPanel.transform.Find("book3")?.GetComponent<Button>()
            };
        }
    }
}
