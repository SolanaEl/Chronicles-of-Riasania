using UnityEngine;
using UnityEngine.UI;

public static partial class MainMenuUIBuilder
{
    static void BuildAchievementsMenu(RectTransform canvasRoot, ref BuiltUI ui)
    {
        int layer = canvasRoot.gameObject.layer;

        ui.achievementsRoot = CreateUIObject("AchievementsMenu", canvasRoot, layer);
        StretchFullScreen(ui.achievementsRoot.GetComponent<RectTransform>());
        ui.achievementsRoot.SetActive(false);

        Image blocker = ui.achievementsRoot.AddComponent<Image>();
        blocker.color = new Color(0f, 0f, 0f, 0.12f);
        blocker.raycastTarget = true;

        ui.achievementsPanel = CreateUIObject("AchievementsPanel", ui.achievementsRoot.transform, layer);
        RectTransform panelRect = ui.achievementsPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;

        Sprite panelSprite = MenuSpriteLoader.Load("winmenuback");
        Vector2 panelSize = panelSprite != null
            ? panelSprite.rect.size * AchievementsPanelScale
            : new Vector2(1040f, 730f);
        panelRect.sizeDelta = panelSize;
        panelRect.localScale = Vector3.one * MenuOverlayPanelScale;

        Image panelBg = ui.achievementsPanel.AddComponent<Image>();
        panelBg.sprite = panelSprite;
        panelBg.preserveAspect = true;
        panelBg.type = Image.Type.Simple;
        panelBg.raycastTarget = true;

        string[] bookIconFiles = { "book1", "book2", "book3" };
        ui.bookButtons = new Button[bookIconFiles.Length];
        Vector2[] bookPositions =
        {
            new Vector2(-panelSize.x * 0.22f, -panelSize.y * 0.04f),
            new Vector2(0f, -panelSize.y * 0.04f),
            new Vector2(panelSize.x * 0.22f, -panelSize.y * 0.04f)
        };

        for (int i = 0; i < bookIconFiles.Length; i++)
        {
            Sprite bookSprite = MenuSpriteLoader.Load(bookIconFiles[i]);
            Vector2 bookSize = bookSprite != null
                ? bookSprite.rect.size * BookIconScale
                : new Vector2(128f, 170f);
            ui.bookButtons[i] = CreateSpriteButton(
                ui.achievementsPanel.transform,
                bookIconFiles[i],
                bookSprite,
                bookPositions[i],
                layer,
                bookSize);
            ui.bookButtons[i].transform.localScale = Vector3.one * MenuBookButtonDisplayScale;
        }

        ui.bookReaderRoot = CreateUIObject("BookReader", ui.achievementsPanel.transform, layer);
        StretchFullScreen(ui.bookReaderRoot.GetComponent<RectTransform>());
        ui.bookReaderRoot.SetActive(false);

        GameObject titleObj = CreateUIObject("BookTitle", ui.bookReaderRoot.transform, layer);
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0f, panelSize.y * 0.24f);
        titleRect.sizeDelta = new Vector2(panelSize.x * 0.72f, panelSize.y * 0.12f);
        ui.bookTitleImage = titleObj.AddComponent<Image>();
        ui.bookTitleImage.preserveAspect = true;
        ui.bookTitleImage.raycastTarget = false;

        GameObject pageObj = CreateUIObject("BookPage", ui.bookReaderRoot.transform, layer);
        RectTransform pageRect = pageObj.GetComponent<RectTransform>();
        pageRect.anchorMin = new Vector2(0.5f, 0.5f);
        pageRect.anchorMax = new Vector2(0.5f, 0.5f);
        pageRect.pivot = new Vector2(0.5f, 0.5f);
        pageRect.anchoredPosition = new Vector2(0f, -panelSize.y * 0.04f);
        pageRect.sizeDelta = new Vector2(panelSize.x * 0.78f, panelSize.y * 0.42f);
        ui.bookPageImage = pageObj.AddComponent<Image>();
        ui.bookPageImage.preserveAspect = true;
        ui.bookPageImage.raycastTarget = false;
        pageRect.localScale = Vector3.one * MenuBookPageDisplayScale;

        Sprite leftArrowSprite = MenuSpriteLoader.Load("leftbutton");
        Sprite rightArrowSprite = MenuSpriteLoader.Load("rightbutton");
        Vector2 arrowSize = leftArrowSprite != null
            ? leftArrowSprite.rect.size * ArrowScale
            : new Vector2(50f, 56f);

        ui.leftArrowButton = CreateSpriteButton(
            ui.bookReaderRoot.transform,
            "LeftArrow",
            leftArrowSprite,
            new Vector2(-panelSize.x * 0.36f, -panelSize.y * 0.04f),
            layer,
            arrowSize);
        ui.leftArrowButton.transform.localScale = Vector3.one * MenuBookArrowDisplayScale;
        ui.leftArrowButton.gameObject.SetActive(false);

        ui.rightArrowButton = CreateSpriteButton(
            ui.bookReaderRoot.transform,
            "RightArrow",
            rightArrowSprite,
            new Vector2(panelSize.x * 0.36f, -panelSize.y * 0.04f),
            layer,
            arrowSize);
        ui.rightArrowButton.transform.localScale = Vector3.one * MenuBookArrowDisplayScale;
        ui.rightArrowButton.gameObject.SetActive(false);

        Sprite closeSprite = MenuSpriteLoader.Load("escape");
        Vector2 closeSize = closeSprite != null
            ? closeSprite.rect.size * 0.55f
            : new Vector2(74f, 74f);
        ui.closeButton = CreateSpriteButton(
            ui.achievementsPanel.transform,
            "CloseButton",
            closeSprite,
            MenuCloseButtonAnchoredPosition,
            layer,
            closeSize);
        ui.closeButton.transform.SetAsLastSibling();
    }
}
