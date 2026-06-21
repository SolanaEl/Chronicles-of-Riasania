using UnityEditor;
using UnityEngine;

public static partial class MainMenuUISetup
{
    static void ApplyReferences(MainMenuController controller, RectTransform canvasRoot, MainMenuUIBuilder.BuiltUI ui)
    {
        SerializedObject so = new SerializedObject(controller);
        so.FindProperty("canvasRoot").objectReferenceValue = canvasRoot;
        so.FindProperty("backMenuRoot").objectReferenceValue = canvasRoot.Find("BackMenu") as RectTransform;
        so.FindProperty("menuButtonsRoot").objectReferenceValue = ui.menuButtonsRoot;
        so.FindProperty("newGameButton").objectReferenceValue = ui.menuButtonsRoot.transform.Find("новая игра")?.GetComponent<UnityEngine.UI.Button>();
        so.FindProperty("continueButton").objectReferenceValue = ui.menuButtonsRoot.transform.Find("продолжить")?.GetComponent<UnityEngine.UI.Button>();
        so.FindProperty("achievementsButton").objectReferenceValue = ui.menuButtonsRoot.transform.Find("достижения")?.GetComponent<UnityEngine.UI.Button>();
        so.FindProperty("settingsButton").objectReferenceValue = ui.menuButtonsRoot.transform.Find("настройки")?.GetComponent<UnityEngine.UI.Button>();
        so.FindProperty("controlsButton").objectReferenceValue = ui.menuButtonsRoot.transform.Find("управление")?.GetComponent<UnityEngine.UI.Button>();
        so.FindProperty("quitButton").objectReferenceValue = ui.menuButtonsRoot.transform.Find("выход")?.GetComponent<UnityEngine.UI.Button>();
        so.FindProperty("achievementsRoot").objectReferenceValue = ui.achievementsRoot;
        so.FindProperty("achievementsPanel").objectReferenceValue = ui.achievementsPanel;
        so.FindProperty("bookReaderRoot").objectReferenceValue = ui.bookReaderRoot;
        so.FindProperty("closeButton").objectReferenceValue = ui.closeButton;
        so.FindProperty("leftArrowButton").objectReferenceValue = ui.leftArrowButton;
        so.FindProperty("rightArrowButton").objectReferenceValue = ui.rightArrowButton;
        so.FindProperty("bookTitleImage").objectReferenceValue = ui.bookTitleImage;
        so.FindProperty("bookPageImage").objectReferenceValue = ui.bookPageImage;

        SerializedProperty bookButtonsProp = so.FindProperty("bookButtons");
        bookButtonsProp.arraySize = ui.bookButtons.Length;
        for (int i = 0; i < ui.bookButtons.Length; i++)
            bookButtonsProp.GetArrayElementAtIndex(i).objectReferenceValue = ui.bookButtons[i];

        ApplySettingsReferences(so, ui);
        ApplyControlsReferences(so, ui);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void ApplySettingsReferences(SerializedObject so, MainMenuUIBuilder.BuiltUI ui)
    {
        so.FindProperty("settingsRoot").objectReferenceValue = ui.settingsRoot;
        so.FindProperty("settingsPanel").objectReferenceValue = ui.settingsPanel;
        so.FindProperty("settingsCloseButton").objectReferenceValue = ui.settingsCloseButton;
        so.FindProperty("settingsPanelController").objectReferenceValue = ui.settingsPanelController;
    }

    static void ApplyControlsReferences(SerializedObject so, MainMenuUIBuilder.BuiltUI ui)
    {
        so.FindProperty("controlsRoot").objectReferenceValue = ui.controlsRoot;
        so.FindProperty("controlsPanel").objectReferenceValue = ui.controlsPanel;
        so.FindProperty("controlsCloseButton").objectReferenceValue = ui.controlsCloseButton;
        so.FindProperty("controlsContentImage").objectReferenceValue = ui.controlsContentImage;
    }
}
