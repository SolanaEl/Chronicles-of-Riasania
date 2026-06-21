using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static partial class MainMenuUISetup
{
    static MainMenuUISetup()
    {
        EditorApplication.delayCall += TryAutoSetup;
        EditorApplication.delayCall += TryEnsureSettingsMenu;
        EditorApplication.delayCall += TryEnsureControlsMenu;
        EditorSceneManager.sceneOpened += OnSceneOpened;
    }

    static void OnSceneOpened(Scene scene, OpenSceneMode mode)
    {
        EditorApplication.delayCall += TryAutoSetup;
        EditorApplication.delayCall += TryEnsureSettingsMenu;
        EditorApplication.delayCall += TryEnsureControlsMenu;
    }

    [MenuItem("Chronicles/Setup Main Menu UI In Hierarchy")]
    public static void SetupMainMenu()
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

        MainMenuUIBuilder.BuiltUI ui = MainMenuUIBuilder.Build(canvasRoot);
        ApplyReferences(controller, canvasRoot, ui);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = ui.settingsRoot != null ? ui.settingsRoot : ui.menuButtonsRoot;
        Debug.Log("Меню главного экрана собрано. Сохраните сцену (Ctrl+S).");
    }

    static void TryAutoSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (SceneManager.GetActiveScene().name != "MainMenu")
            return;

        MainMenuController controller = Object.FindObjectOfType<MainMenuController>();
        if (controller == null)
            return;

        RectTransform canvasRoot = controller.GetComponent<RectTransform>();
        if (canvasRoot == null)
            return;

        Transform menuButtons = canvasRoot.Find("MenuButtons");
        if (menuButtons != null && IsMenuLayoutCurrent(menuButtons))
            return;

        MainMenuUIBuilder.BuiltUI ui = MainMenuUIBuilder.Build(canvasRoot);
        ApplyReferences(controller, canvasRoot, ui);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Меню главного экрана обновлено. Сохраните сцену (Ctrl+S).");
    }

    static bool IsMenuLayoutCurrent(Transform menuButtons)
    {
        if (menuButtons == null)
            return false;

        Transform logo = menuButtons.Find("chronicles");
        if (logo == null || logo.GetComponent<RectTransform>() == null)
            return false;

        return menuButtons.Find("управление") != null;
    }
}
