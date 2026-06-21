using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class MainMenuController
{
    private int currentBookIndex = -1;
    private int currentPageIndex;
    private List<Sprite> currentPages = new List<Sprite>();

    private readonly string[][] bookPageFiles =
    {
        new[] { "book1text1", "book1text2", "boo1text3" },
        new[] { "book2text1", "book2text2" },
        new[] { "book3text1", "book3text2" }
    };

    private readonly string[] bookTitleFiles = { "book1text", "book2text", "book3text" };

    void OpenAchievements()
    {
        if (achievementsRoot == null)
            return;

        if (settingsRoot != null)
            settingsRoot.SetActive(false);

        if (controlsRoot != null)
            controlsRoot.SetActive(false);

        achievementsRoot.SetActive(true);

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        currentBookIndex = -1;
        SetBookIconsVisible(true);
        AchievementBookProgress.ApplyVisuals(bookButtons);

        if (menuButtonsRoot != null)
            menuButtonsRoot.SetActive(false);

        BringCloseButtonToFront();
        SetBlur(true);
    }

    void CloseAchievements()
    {
        if (achievementsRoot == null)
            return;

        achievementsRoot.SetActive(false);

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        currentBookIndex = -1;
        SetBookIconsVisible(true);

        if (menuButtonsRoot != null)
            menuButtonsRoot.SetActive(true);

        SetBlur(false);
    }

    void CloseBookView()
    {
        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        currentBookIndex = -1;
        SetBookIconsVisible(true);
        AchievementBookProgress.ApplyVisuals(bookButtons);
        BringCloseButtonToFront();
    }

    void OpenBook(int bookIndex)
    {
        if (!AchievementBookProgress.IsBookUnlocked(bookIndex))
            return;

        currentBookIndex = bookIndex;
        currentPageIndex = 0;
        currentPages.Clear();

        foreach (string pageFile in bookPageFiles[bookIndex])
        {
            Sprite page = LoadMenuSprite(pageFile);
            if (page != null)
                currentPages.Add(page);
        }

        if (bookTitleImage != null)
            bookTitleImage.sprite = LoadMenuSprite(bookTitleFiles[bookIndex]);

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(true);

        SetBookIconsVisible(false);
        RefreshBookPage();
        BringCloseButtonToFront();
    }

    void ShowPreviousPage()
    {
        if (currentPages.Count == 0 || currentPageIndex <= 0)
            return;

        currentPageIndex--;
        RefreshBookPage();
    }

    void ShowNextPage()
    {
        if (currentPages.Count == 0 || currentPageIndex >= currentPages.Count - 1)
            return;

        currentPageIndex++;
        RefreshBookPage();
    }

    void SetBookIconsVisible(bool visible)
    {
        if (bookButtons == null)
            return;

        foreach (Button bookButton in bookButtons)
        {
            if (bookButton != null)
                bookButton.gameObject.SetActive(visible);
        }
    }

    void RefreshBookPage()
    {
        if (currentPages.Count == 0 || bookPageImage == null)
            return;

        bookPageImage.sprite = currentPages[currentPageIndex];

        bool showLeft = currentPageIndex > 0;
        bool showRight = currentPageIndex < currentPages.Count - 1;

        if (leftArrowButton != null)
            leftArrowButton.gameObject.SetActive(showLeft);

        if (rightArrowButton != null)
            rightArrowButton.gameObject.SetActive(showRight);
    }

    void BringCloseButtonToFront()
    {
        if (closeButton != null)
            closeButton.transform.SetAsLastSibling();
    }

    static Sprite LoadMenuSprite(string fileName) => MenuSpriteLoader.Load(fileName);
}
