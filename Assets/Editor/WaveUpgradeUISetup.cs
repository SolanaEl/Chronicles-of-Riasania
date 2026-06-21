using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class WaveUpgradeUISetup
{
    static WaveUpgradeUISetup()
    {
        EditorApplication.delayCall += TryAutoSetup;
    }

    [InitializeOnLoadMethod]
    static void Register()
    {
        EditorApplication.delayCall += TryAutoSetup;
    }

    [MenuItem("Chronicles/Setup Wave Upgrade UI In Hierarchy")]
    public static void SetupInHierarchy()
    {
        Canvas canvas = FindGameplayCanvas();
        if (canvas == null)
        {
            Debug.LogError("Canvas не найден в сцене.");
            return;
        }

        SetupInHierarchySilent(canvas);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("WaveUpgradeUI добавлен на Canvas. Сохраните сцену (Ctrl+S).");
    }

    public static void SetupInHierarchySilent(Canvas canvas)
    {
        if (canvas == null)
            return;

        WaveUpgradeUIBuilder.BuiltUI built = WaveUpgradeUIBuilder.Build(canvas.GetComponent<RectTransform>());
        EnsureUpgradeBackdrop(canvas.transform);
        PlaceBeforePauseUi(built.root.transform, canvas.transform);
        WaveUpgradeManager.EnsureInstance();
    }

    static void EnsureUpgradeBackdrop(Transform canvasRoot)
    {
        Transform upgradeUi = canvasRoot.Find("WaveUpgradeUI");
        if (upgradeUi == null)
            return;

        WaveUpgradeUIBuilder.EnsureDarkOverlay(upgradeUi, upgradeUi.gameObject.layer);
        WaveUpgradeUIBuilder.ConfigureExistingRoot(upgradeUi.gameObject);
    }

    static void TryAutoSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (SceneManager.GetActiveScene().name != "RiasaniaScene")
            return;

        Canvas canvas = FindGameplayCanvas();
        if (canvas == null || canvas.transform.Find("WaveUpgradeUI") != null)
            return;

        WaveUpgradeUIBuilder.BuiltUI built = WaveUpgradeUIBuilder.Build(canvas.GetComponent<RectTransform>());
        EnsureUpgradeBackdrop(canvas.transform);
        PlaceBeforePauseUi(built.root.transform, canvas.transform);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("WaveUpgradeUI добавлен. Сохраните сцену (Ctrl+S).");
    }

    static Canvas FindGameplayCanvas()
    {
        GameObject canvasObject = GameObject.Find("Canvas");
        if (canvasObject != null)
        {
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            if (canvas != null)
                return canvas;
        }

        return Object.FindObjectOfType<Canvas>();
    }

    static void PlaceBeforePauseUi(Transform upgradeUi, Transform canvasRoot)
    {
        Transform pauseUi = canvasRoot.Find("PauseUI");
        if (pauseUi == null)
        {
            upgradeUi.SetAsLastSibling();
            return;
        }

        upgradeUi.SetSiblingIndex(pauseUi.GetSiblingIndex());
        pauseUi.SetAsLastSibling();
        upgradeUi.SetAsLastSibling();
    }
}
