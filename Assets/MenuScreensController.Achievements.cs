using UnityEngine;
using UnityEngine.UI;

public partial class MenuScreensController
{
    public void OpenAchievements()
    {
        if (achievementsRoot == null)
            return;

        CloseSettings();
        CloseControls();

        achievementsRoot.SetActive(true);

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        currentBookIndex = -1;
        SetBookIconsVisible(true);
        AchievementBookProgress.ApplyVisuals(bookButtons);
        hideParentUi?.Invoke();
        BringCloseButtonToFront();
        SetBlur(true);
    }

    public void CloseAchievements()
    {
        if (achievementsRoot == null)
            return;

        achievementsRoot.SetActive(false);

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        currentBookIndex = -1;
        SetBookIconsVisible(true);
        showParentUi?.Invoke();
        SetBlur(false);
    }

    void OnAchievementsCloseClicked()
    {
        if (bookReaderRoot != null && bookReaderRoot.activeSelf)
            CloseBookView();
        else
            CloseAchievements();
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
            Sprite page = MenuSpriteLoader.Load(pageFile);
            if (page != null)
                currentPages.Add(page);
        }

        if (bookTitleImage != null)
            bookTitleImage.sprite = MenuSpriteLoader.Load(bookTitleFiles[bookIndex]);

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(true);

        SetBookIconsVisible(false);
        RefreshBookPage();
        BringCloseButtonToFront();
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
}
