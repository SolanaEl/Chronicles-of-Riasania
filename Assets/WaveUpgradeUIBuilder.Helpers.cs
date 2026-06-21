using UnityEngine;
using UnityEngine.UI;

public static partial class WaveUpgradeUIBuilder
{
    static Button CreateCardButton(
        string name,
        Transform parent,
        int layer,
        Vector2 anchoredPosition)
    {
        GameObject obj = CreateUiObject(name, parent, layer);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = CardSize;
        rect.anchoredPosition = anchoredPosition;
        rect.localScale = Vector3.one;

        Image image = obj.AddComponent<Image>();
        image.preserveAspect = true;
        image.type = Image.Type.Simple;
        image.raycastTarget = true;

        Button button = obj.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.75f);
        colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.75f);
        button.colors = colors;

        return button;
    }

    static GameObject CreateUiObject(string name, Transform parent, int layer)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        obj.layer = layer;
        obj.transform.SetParent(parent, false);
        return obj;
    }

    static void StretchFullScreen(RectTransform rect)
    {
        StretchFullScreenPublic(rect);
    }

    public static void StretchFullScreenPublic(RectTransform rect)
    {
        if (rect == null)
            return;

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.localScale = Vector3.one;
    }
}
