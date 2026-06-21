using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class GameplayPauseBlurSetup
{
    [MenuItem("Chronicles/Ensure PauseBlurLayer In Hierarchy")]
    public static void EnsureInHierarchyMenu()
    {
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Canvas не найден в сцене.");
            return;
        }

        if (EnsurePauseBlurLayer(canvas.transform))
            Debug.Log("PauseBlurLayer добавлен на Canvas. Сохраните сцену (Ctrl+S).");
        else
            Debug.Log("PauseBlurLayer уже есть на Canvas.");

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    public static bool EnsurePauseBlurLayer(Transform canvasRoot)
    {
        if (canvasRoot == null)
            return false;

        Transform existing = canvasRoot.Find("PauseBlurLayer");
        if (existing != null)
        {
            Configure(existing);
            PlaceBeforePauseUi(existing, canvasRoot);
            return false;
        }

        int layer = canvasRoot.gameObject.layer;
        GameObject blurObject = new GameObject(
            "PauseBlurLayer",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(RawImage));

        blurObject.layer = layer;
        blurObject.transform.SetParent(canvasRoot, false);
        Configure(blurObject.transform);
        PlaceBeforePauseUi(blurObject.transform, canvasRoot);
        return true;
    }

    static void Configure(Transform blurTransform)
    {
        RectTransform rect = blurTransform.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.localScale = Vector3.one;

        RawImage rawImage = blurTransform.GetComponent<RawImage>();
        rawImage.color = new Color(0.14207903f, 0.1613001f, 0.24528301f, 1f);
        rawImage.raycastTarget = false;
        rawImage.uvRect = new Rect(0f, 0f, 1f, 1f);

        blurTransform.gameObject.SetActive(false);
    }

    static void PlaceBeforePauseUi(Transform blurTransform, Transform canvasRoot)
    {
        Transform pauseUi = canvasRoot.Find("PauseUI");
        if (pauseUi == null)
        {
            blurTransform.SetAsFirstSibling();
            return;
        }

        blurTransform.SetSiblingIndex(pauseUi.GetSiblingIndex());
        pauseUi.SetAsLastSibling();
    }
}
