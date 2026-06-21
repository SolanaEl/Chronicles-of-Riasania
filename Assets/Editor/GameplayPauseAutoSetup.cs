using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class GameplayPauseAutoSetup
{
    static GameplayPauseAutoSetup()
    {
        EditorApplication.delayCall += TrySetup;
        EditorSceneManager.sceneOpened += OnSceneOpened;
    }

    static void OnSceneOpened(Scene scene, OpenSceneMode mode)
    {
        EditorApplication.delayCall += TrySetup;
    }

    static void TrySetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (SceneManager.GetActiveScene().name != "RiasaniaScene")
            return;

        Canvas canvas = GameObject.Find("Canvas")?.GetComponent<Canvas>();
        if (canvas == null)
            return;

        RectTransform canvasRoot = canvas.GetComponent<RectTransform>();
        if (canvasRoot == null)
            return;

        bool changed = false;

        if (canvasRoot.Find("PauseUI") == null)
        {
            MainMenuUIBuilder.BuildGameplayPauseUI(canvasRoot);
            changed = true;
        }

        if (GameplayPauseBlurSetup.EnsurePauseBlurLayer(canvasRoot))
            changed = true;

        GameObject systems = GameObject.Find("GameSystems");
        if (systems == null)
            systems = new GameObject("GameSystems");

        if (systems.GetComponent<PauseMenuController>() == null)
        {
            systems.AddComponent<PauseMenuController>();
            changed = true;
        }

        if (changed)
        {
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Pause UI добавлен в RiasaniaScene. Сохраните сцену (Ctrl+S).");
        }
    }
}
