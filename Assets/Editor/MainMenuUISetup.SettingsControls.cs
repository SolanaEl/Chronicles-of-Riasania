using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static partial class MainMenuUISetup
{
    [MenuItem("Chronicles/Setup Settings Menu In Hierarchy")]
    public static void SetupSettingsMenuOnly()
    {
        MainMenuController controller = Object.FindObjectOfType<MainMenuController>();
        if (controller == null)
        {
            Debug.LogError("MainMenuController не найден в сцене.");
            return;
        }

        RectTransform canvasRoot = controller.GetComponent<RectTransform>();
        if (canvasRoot == null)
        {
            Debug.LogError("MainMenuController должен быть на Canvas.");
            return;
        }

        MainMenuUIBuilder.BuiltUI ui = MainMenuUIBuilder.BuildSettingsOnly(canvasRoot);
        SerializedObject so = new SerializedObject(controller);
        ApplySettingsReferences(so, ui);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = ui.settingsRoot;
        Debug.Log("Меню настроек собрано. Сохраните сцену (Ctrl+S).");
    }

    static void TryEnsureSettingsMenu()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (SceneManager.GetActiveScene().name != "MainMenu")
            return;

        MainMenuController controller = Object.FindObjectOfType<MainMenuController>();
        if (controller == null)
            return;

        RectTransform canvasRoot = controller.GetComponent<RectTransform>();
        if (canvasRoot == null || canvasRoot.Find("SettingsMenu") != null)
            return;

        MainMenuUIBuilder.BuiltUI ui = MainMenuUIBuilder.BuildSettingsOnly(canvasRoot);
        SerializedObject so = new SerializedObject(controller);
        ApplySettingsReferences(so, ui);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Меню настроек добавлено. Сохраните сцену (Ctrl+S).");
    }

    [MenuItem("Chronicles/Setup Controls Menu In Hierarchy")]
    public static void SetupControlsMenuOnly()
    {
        MainMenuController controller = Object.FindObjectOfType<MainMenuController>();
        if (controller == null)
        {
            Debug.LogError("MainMenuController не найден в сцене.");
            return;
        }

        RectTransform canvasRoot = controller.GetComponent<RectTransform>();
        if (canvasRoot == null)
        {
            Debug.LogError("MainMenuController должен быть на Canvas.");
            return;
        }

        MainMenuUIBuilder.BuiltUI ui = MainMenuUIBuilder.BuildControlsOnly(canvasRoot);
        SerializedObject so = new SerializedObject(controller);
        ApplyControlsReferences(so, ui);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = ui.controlsRoot;
        Debug.Log("Меню управления собрано. Сохраните сцену (Ctrl+S).");
    }

    static void TryEnsureControlsMenu()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (SceneManager.GetActiveScene().name != "MainMenu")
            return;

        MainMenuController controller = Object.FindObjectOfType<MainMenuController>();
        if (controller == null)
            return;

        RectTransform canvasRoot = controller.GetComponent<RectTransform>();
        if (canvasRoot == null || canvasRoot.Find("ControlsMenu") != null)
            return;

        MainMenuUIBuilder.BuiltUI ui = MainMenuUIBuilder.BuildControlsOnly(canvasRoot);
        SerializedObject so = new SerializedObject(controller);
        ApplyControlsReferences(so, ui);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Меню управления добавлено. Сохраните сцену (Ctrl+S).");
    }
}
