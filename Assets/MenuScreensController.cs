using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class MenuScreensController : MonoBehaviour
{
    [SerializeField] private float blurAmount = 3.5f;
    [SerializeField] private Graphic blurTargetGraphic;

    [SerializeField] private GameObject settingsRoot;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button settingsCloseButton;
    [SerializeField] private SettingsPanelController settingsPanelController;

    [SerializeField] private GameObject controlsRoot;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private Button controlsCloseButton;
    [SerializeField] private Image controlsContentImage;

    [SerializeField] private GameObject achievementsRoot;
    [SerializeField] private GameObject achievementsPanel;
    [SerializeField] private GameObject bookReaderRoot;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button leftArrowButton;
    [SerializeField] private Button rightArrowButton;
    [SerializeField] private Image bookTitleImage;
    [SerializeField] private Image bookPageImage;
    [SerializeField] private Button[] bookButtons;

    Material blurMaterialInstance;
    Material defaultMaterial;
    int currentBookIndex = -1;
    int currentPageIndex;
    readonly List<Sprite> currentPages = new List<Sprite>();

    System.Action hideParentUi;
    System.Action showParentUi;

    readonly string[][] bookPageFiles =
    {
        new[] { "book1text1", "book1text2", "boo1text3" },
        new[] { "book2text1", "book2text2" },
        new[] { "book3text1", "book3text2" }
    };

    readonly string[] bookTitleFiles = { "book1text", "book2text", "book3text" };

    public void Configure(
        MainMenuUIBuilder.BuiltUI ui,
        Graphic blurImage,
        System.Action onHideParent,
        System.Action onShowParent)
    {
        blurTargetGraphic = blurImage;
        hideParentUi = onHideParent;
        showParentUi = onShowParent;

        settingsRoot = ui.settingsRoot;
        settingsPanel = ui.settingsPanel;
        settingsCloseButton = ui.settingsCloseButton;
        settingsPanelController = ui.settingsPanelController;
        controlsRoot = ui.controlsRoot;
        controlsPanel = ui.controlsPanel;
        controlsCloseButton = ui.controlsCloseButton;
        controlsContentImage = ui.controlsContentImage;
        achievementsRoot = ui.achievementsRoot;
        achievementsPanel = ui.achievementsPanel;
        bookReaderRoot = ui.bookReaderRoot;
        closeButton = ui.closeButton;
        leftArrowButton = ui.leftArrowButton;
        rightArrowButton = ui.rightArrowButton;
        bookTitleImage = ui.bookTitleImage;
        bookPageImage = ui.bookPageImage;
        bookButtons = ui.bookButtons;

        if (blurTargetGraphic != null)
            defaultMaterial = blurTargetGraphic.material;

        WireOverlayButtons();
        HideAllOverlays();
    }

    void WireOverlayButtons()
    {
        BindButton(closeButton, OnAchievementsCloseClicked);
        BindButton(settingsCloseButton, CloseSettings);
        BindButton(controlsCloseButton, CloseControls);
        BindButton(leftArrowButton, ShowPreviousPage);
        BindButton(rightArrowButton, ShowNextPage);

        if (bookButtons != null)
        {
            for (int i = 0; i < bookButtons.Length; i++)
            {
                int bookIndex = i;
                Button bookButton = bookButtons[i];
                if (bookButton == null)
                    continue;

                bookButton.onClick.RemoveAllListeners();
                bookButton.onClick.AddListener(() => OpenBook(bookIndex));
            }
        }
    }

    public void HideAllOverlays()
    {
        if (achievementsRoot != null)
            achievementsRoot.SetActive(false);

        if (settingsRoot != null)
            settingsRoot.SetActive(false);

        if (controlsRoot != null)
            controlsRoot.SetActive(false);

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        SetBlur(false);
    }

    public bool HandleEscape()
    {
        if (settingsRoot != null && settingsRoot.activeSelf)
        {
            CloseSettings();
            return true;
        }

        if (controlsRoot != null && controlsRoot.activeSelf)
        {
            CloseControls();
            return true;
        }

        if (achievementsRoot == null || !achievementsRoot.activeSelf)
            return false;

        if (bookReaderRoot != null && bookReaderRoot.activeSelf)
            CloseBookView();
        else
            CloseAchievements();

        return true;
    }

    static void BindButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null || action == null)
            return;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }
}
