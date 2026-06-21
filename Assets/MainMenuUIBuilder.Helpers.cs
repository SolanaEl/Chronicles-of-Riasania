using UnityEngine;
using UnityEngine.UI;

public static partial class MainMenuUIBuilder
{
    static void RemoveLegacyButtons(RectTransform canvasRoot)
    {
        Transform backMenu = canvasRoot.Find("BackMenu");
        if (backMenu == null)
            return;

        foreach (string name in new[] { "Start", "Settings", "Exit" })
        {
            Transform child = backMenu.Find(name);
            if (child != null)
                Object.DestroyImmediate(child.gameObject);
        }
    }

    static void DestroyIfExists(Transform parent, string name)
    {
        Transform existing = parent.Find(name);
        if (existing == null)
            return;

        if (Application.isPlaying)
            Object.Destroy(existing.gameObject);
        else
            Object.DestroyImmediate(existing.gameObject);
    }

    static void DestroyWorldSpaceChronicles(Transform canvasRoot)
    {
        Transform stray = canvasRoot.Find("chronicles");
        if (stray == null)
            return;

        if (stray.GetComponent<RectTransform>() != null)
            return;

        if (Application.isPlaying)
            Object.Destroy(stray.gameObject);
        else
            Object.DestroyImmediate(stray.gameObject);
    }

    static GameObject CreateUIObject(string name, Transform parent, int layer)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        obj.layer = layer;
        return obj;
    }

    static void StretchFullScreen(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    static Button CreateMenuButton(Transform parent, string name, Sprite sprite, int layer)
    {
        return CreateSpriteButton(parent, name, sprite, Vector2.zero, layer, MenuButtonSize, true);
    }

    static Button CreateSpriteButton(
        Transform parent,
        string name,
        Sprite sprite,
        Vector2 anchoredPosition,
        int layer,
        Vector2? sizeOverride = null,
        bool layoutColumnItem = false)
    {
        GameObject obj = CreateUIObject(name, parent, layer);
        RectTransform rect = obj.GetComponent<RectTransform>();
        if (layoutColumnItem)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.localScale = Vector3.one;
        }
        else
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
        }

        rect.sizeDelta = sizeOverride ?? (sprite != null ? sprite.rect.size : new Vector2(160f, 40f));

        Image image = obj.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = true;
        image.type = Image.Type.Simple;

        Button button = obj.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.75f);
        button.colors = colors;

        return button;
    }

    static Vector2 FitSpriteSize(Vector2 spriteSize, Vector2 maxSize)
    {
        if (spriteSize.x <= 0f || spriteSize.y <= 0f)
            return maxSize;

        float scale = Mathf.Min(maxSize.x / spriteSize.x, maxSize.y / spriteSize.y);
        return spriteSize * scale;
    }

    static void SetCloseButtonPosition(Transform panel)
    {
        if (panel == null)
            return;

        Transform closeButton = panel.Find("CloseButton");
        if (closeButton is RectTransform rect)
            rect.anchoredPosition = MenuCloseButtonAnchoredPosition;
    }

    static void SetLocalScale(Transform parent, string childName, float scale)
    {
        if (parent == null || string.IsNullOrEmpty(childName))
            return;

        Transform child = parent.Find(childName);
        if (child != null)
            child.localScale = Vector3.one * scale;
    }

    static void SetLocalScale(Transform transform, float scale)
    {
        if (transform != null)
            transform.localScale = Vector3.one * scale;
    }
}
