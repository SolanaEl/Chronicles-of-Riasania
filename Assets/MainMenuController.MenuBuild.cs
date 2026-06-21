using UnityEngine;
using UnityEngine.UI;

public partial class MainMenuController
{
    private Image backMenuImage;
    private Material defaultMaterial;

    bool NeedsMenuRebuild()
    {
        if (menuButtonsRoot == null)
            return true;

        Transform root = menuButtonsRoot.transform;
        Transform logo = root.Find("chronicles");
        if (logo == null || logo.GetComponent<RectTransform>() == null)
            return true;

        return root.Find("управление") == null;
    }

    void ApplyBuiltMenu(MainMenuUIBuilder.BuiltUI ui)
    {
        menuButtonsRoot = ui.menuButtonsRoot;
        achievementsRoot = ui.achievementsRoot;
        achievementsPanel = ui.achievementsPanel;
        bookReaderRoot = ui.bookReaderRoot;
        closeButton = ui.closeButton;
        leftArrowButton = ui.leftArrowButton;
        rightArrowButton = ui.rightArrowButton;
        bookTitleImage = ui.bookTitleImage;
        bookPageImage = ui.bookPageImage;
        bookButtons = ui.bookButtons;
        ApplyBuiltSettings(ui);
        ApplyBuiltControls(ui);
        newGameButton = menuButtonsRoot.transform.Find("новая игра")?.GetComponent<Button>();
        continueButton = menuButtonsRoot.transform.Find("продолжить")?.GetComponent<Button>();
        achievementsButton = menuButtonsRoot.transform.Find("достижения")?.GetComponent<Button>();
        settingsButton = menuButtonsRoot.transform.Find("настройки")?.GetComponent<Button>();
        controlsButton = menuButtonsRoot.transform.Find("управление")?.GetComponent<Button>();
        quitButton = menuButtonsRoot.transform.Find("выход")?.GetComponent<Button>();
    }

    void ApplyBuiltSettings(MainMenuUIBuilder.BuiltUI ui)
    {
        settingsRoot = ui.settingsRoot;
        settingsPanel = ui.settingsPanel;
        settingsCloseButton = ui.settingsCloseButton;
        settingsPanelController = ui.settingsPanelController;
    }

    void ApplyBuiltControls(MainMenuUIBuilder.BuiltUI ui)
    {
        controlsRoot = ui.controlsRoot;
        controlsPanel = ui.controlsPanel;
        controlsCloseButton = ui.controlsCloseButton;
        controlsContentImage = ui.controlsContentImage;
    }

    void ResolveReferences()
    {
        if (sceneLoader == null)
            sceneLoader = FindObjectOfType<SceneLoader>();

        if (canvasRoot == null)
        {
            Canvas canvas = GetComponent<Canvas>();
            if (canvas == null)
                canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
                canvasRoot = canvas.GetComponent<RectTransform>();
        }

        if (backMenuRoot == null && canvasRoot != null)
        {
            Transform backMenu = canvasRoot.Find("BackMenu");
            if (backMenu != null)
                backMenuRoot = backMenu.GetComponent<RectTransform>();
        }

        if (backMenuRoot != null)
        {
            backMenuImage = backMenuRoot.GetComponent<Image>();
            if (backMenuImage != null)
                defaultMaterial = backMenuImage.material;
        }

        if (menuButtonsRoot == null && canvasRoot != null)
            menuButtonsRoot = canvasRoot.Find("MenuButtons")?.gameObject;

        if (achievementsRoot == null && canvasRoot != null)
            achievementsRoot = canvasRoot.Find("AchievementsMenu")?.gameObject;

        if (settingsRoot == null && canvasRoot != null)
            settingsRoot = canvasRoot.Find("SettingsMenu")?.gameObject;

        if (settingsPanel == null && settingsRoot != null)
            settingsPanel = settingsRoot.transform.Find("SettingsPanel")?.gameObject;

        if (settingsCloseButton == null && settingsPanel != null)
            settingsCloseButton = settingsPanel.transform.Find("CloseButton")?.GetComponent<Button>();

        if (settingsPanelController == null && settingsPanel != null)
            settingsPanelController = settingsPanel.GetComponent<SettingsPanelController>();

        if (controlsRoot == null && canvasRoot != null)
            controlsRoot = canvasRoot.Find("ControlsMenu")?.gameObject;

        if (controlsPanel == null && controlsRoot != null)
            controlsPanel = controlsRoot.transform.Find("ControlsPanel")?.gameObject;

        if (controlsCloseButton == null && controlsPanel != null)
            controlsCloseButton = controlsPanel.transform.Find("CloseButton")?.GetComponent<Button>();

        if (controlsContentImage == null && controlsPanel != null)
            controlsContentImage = controlsPanel.transform.Find("ControlsContent")?.GetComponent<Image>();

        if (achievementsPanel == null && achievementsRoot != null)
            achievementsPanel = achievementsRoot.transform.Find("AchievementsPanel")?.gameObject;

        if (bookReaderRoot == null && achievementsPanel != null)
            bookReaderRoot = achievementsPanel.transform.Find("BookReader")?.gameObject;

        if (newGameButton == null && menuButtonsRoot != null)
            newGameButton = menuButtonsRoot.transform.Find("новая игра")?.GetComponent<Button>();

        if (continueButton == null && menuButtonsRoot != null)
            continueButton = menuButtonsRoot.transform.Find("продолжить")?.GetComponent<Button>();

        if (achievementsButton == null && menuButtonsRoot != null)
            achievementsButton = menuButtonsRoot.transform.Find("достижения")?.GetComponent<Button>();

        if (settingsButton == null && menuButtonsRoot != null)
            settingsButton = menuButtonsRoot.transform.Find("настройки")?.GetComponent<Button>();

        if (controlsButton == null && menuButtonsRoot != null)
            controlsButton = menuButtonsRoot.transform.Find("управление")?.GetComponent<Button>();

        if (quitButton == null && menuButtonsRoot != null)
            quitButton = menuButtonsRoot.transform.Find("выход")?.GetComponent<Button>();

        if (closeButton == null && achievementsPanel != null)
            closeButton = achievementsPanel.transform.Find("CloseButton")?.GetComponent<Button>();

        if (leftArrowButton == null && bookReaderRoot != null)
            leftArrowButton = bookReaderRoot.transform.Find("LeftArrow")?.GetComponent<Button>();

        if (rightArrowButton == null && bookReaderRoot != null)
            rightArrowButton = bookReaderRoot.transform.Find("RightArrow")?.GetComponent<Button>();

        if (bookTitleImage == null && bookReaderRoot != null)
            bookTitleImage = bookReaderRoot.transform.Find("BookTitle")?.GetComponent<Image>();

        if (bookPageImage == null && bookReaderRoot != null)
            bookPageImage = bookReaderRoot.transform.Find("BookPage")?.GetComponent<Image>();

        if ((bookButtons == null || bookButtons.Length == 0) && achievementsPanel != null)
        {
            bookButtons = new[]
            {
                achievementsPanel.transform.Find("book1")?.GetComponent<Button>(),
                achievementsPanel.transform.Find("book2")?.GetComponent<Button>(),
                achievementsPanel.transform.Find("book3")?.GetComponent<Button>()
            };
        }
    }
}
