using UnityEngine;
using UnityEngine.UI;

public static partial class MainMenuUIBuilder
{
    public struct BuiltUI
    {
        public GameObject menuButtonsRoot;
        public GameObject achievementsRoot;
        public GameObject achievementsPanel;
        public GameObject bookReaderRoot;
        public Button closeButton;
        public Button leftArrowButton;
        public Button rightArrowButton;
        public Image bookTitleImage;
        public Image bookPageImage;
        public Button[] bookButtons;
        public GameObject settingsRoot;
        public GameObject settingsPanel;
        public Button settingsCloseButton;
        public SettingsPanelController settingsPanelController;
        public GameObject controlsRoot;
        public GameObject controlsPanel;
        public Button controlsCloseButton;
        public Image controlsContentImage;
    }

    public struct BuiltPauseUI
    {
        public GameObject pauseUiRoot;
        public Button pauseToggleButton;
        public GameObject pauseMenuRoot;
        public Button pausePanelCloseButton;
        public Button saveButton;
        public Button achievementsButton;
        public Button settingsButton;
        public Button controlsButton;
        public Button toMenuButton;
        public BuiltUI overlays;
    }

    public static BuiltUI Build(RectTransform canvasRoot)
    {
        RemoveLegacyButtons(canvasRoot);
        DestroyWorldSpaceChronicles(canvasRoot);
        DestroyIfExists(canvasRoot, "MenuButtons");
        DestroyIfExists(canvasRoot, "AchievementsMenu");
        DestroyIfExists(canvasRoot, "SettingsMenu");
        DestroyIfExists(canvasRoot, "ControlsMenu");

        BuiltUI ui = default;
        ui.menuButtonsRoot = BuildMenuButtons(canvasRoot);
        BuildAchievementsMenu(canvasRoot, ref ui);
        BuildSettingsMenu(canvasRoot, ref ui);
        BuildControlsMenu(canvasRoot, ref ui);
        return ui;
    }

    public static BuiltUI BuildSettingsOnly(RectTransform canvasRoot)
    {
        DestroyIfExists(canvasRoot, "SettingsMenu");
        BuiltUI ui = default;
        BuildSettingsMenu(canvasRoot, ref ui);
        return ui;
    }

    public static BuiltUI BuildControlsOnly(RectTransform canvasRoot)
    {
        DestroyIfExists(canvasRoot, "ControlsMenu");
        BuiltUI ui = default;
        BuildControlsMenu(canvasRoot, ref ui);
        return ui;
    }

    public static BuiltUI BuildOverlaysOnly(RectTransform canvasRoot)
    {
        BuiltUI ui = default;
        BuildAchievementsMenu(canvasRoot, ref ui);
        BuildSettingsMenu(canvasRoot, ref ui);
        BuildControlsMenu(canvasRoot, ref ui);
        return ui;
    }
}
