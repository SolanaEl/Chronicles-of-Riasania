using UnityEngine;
using UnityEngine.UI;

public static partial class MainMenuUIBuilder
{
    static GameObject BuildMenuButtons(RectTransform canvasRoot)
    {
        int layer = canvasRoot.gameObject.layer;
        GameObject root = CreateUIObject("MenuButtons", canvasRoot, layer);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0.5f, 0.5f);
        rootRect.anchorMax = new Vector2(0.5f, 0.5f);
        rootRect.pivot = new Vector2(0.5f, 0.5f);
        rootRect.anchoredPosition = new Vector2(MenuColumnOffsetX, MenuColumnOffsetY);
        rootRect.sizeDelta = Vector2.zero;
        rootRect.localScale = Vector3.one * MenuButtonsScale;

        VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = MenuButtonSpacing;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        AddChroniclesLogo(root.transform, layer);

        string[] buttonFiles = { "новая игра", "продолжить", "достижения", "настройки", "управление", "выход" };
        for (int i = 0; i < buttonFiles.Length; i++)
        {
            Sprite sprite = MenuSpriteLoader.Load(buttonFiles[i]);
            Button button = CreateMenuButton(root.transform, buttonFiles[i], sprite, layer);
            if (buttonFiles[i] == "продолжить")
                button.interactable = false;
        }

        root.transform.SetAsLastSibling();
        return root;
    }

    static void AddChroniclesLogo(Transform parent, int layer)
    {
        Sprite sprite = MenuSpriteLoader.Load("chronicles");
        GameObject obj = CreateUIObject("chronicles", parent, layer);
        RectTransform rect = obj.GetComponent<RectTransform>();
        float aspect = sprite != null && sprite.rect.width > 0f
            ? sprite.rect.height / sprite.rect.width
            : 0.54f;
        Vector2 size = new Vector2(ChroniclesLogoWidth, ChroniclesLogoWidth * aspect);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.localScale = Vector3.one;
        rect.sizeDelta = size;

        Image image = obj.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.type = Image.Type.Simple;

        LayoutElement layoutElement = obj.AddComponent<LayoutElement>();
        layoutElement.preferredWidth = size.x;
        layoutElement.preferredHeight = size.y;
        layoutElement.minWidth = size.x;
        layoutElement.minHeight = size.y;
        layoutElement.flexibleWidth = 0f;
        layoutElement.flexibleHeight = 0f;

        GameObject spacer = CreateUIObject("LogoSpacer", parent, layer);
        LayoutElement spacerLayout = spacer.AddComponent<LayoutElement>();
        spacerLayout.preferredHeight = MenuLogoBottomSpacing;
        spacerLayout.minHeight = MenuLogoBottomSpacing;
    }
}
