using UnityEngine;
using UnityEngine.UI;

public partial class MainMenuController : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private SceneLoader sceneLoader;
    [SerializeField] private RectTransform canvasRoot;
    [SerializeField] private RectTransform backMenuRoot;

    [Header("Blur")]
    [SerializeField] private float blurAmount = 3.5f;

    [Header("UI - меню")]
    [SerializeField] private GameObject menuButtonsRoot;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button achievementsButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button quitButton;

    [Header("UI - настройки")]
    [SerializeField] private GameObject settingsRoot;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button settingsCloseButton;
    [SerializeField] private SettingsPanelController settingsPanelController;

    [Header("UI - управление")]
    [SerializeField] private GameObject controlsRoot;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private Button controlsCloseButton;
    [SerializeField] private Image controlsContentImage;

    [Header("UI - достижения")]
    [SerializeField] private GameObject achievementsRoot;
    [SerializeField] private GameObject achievementsPanel;
    [SerializeField] private GameObject bookReaderRoot;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button leftArrowButton;
    [SerializeField] private Button rightArrowButton;
    [SerializeField] private Image bookTitleImage;
    [SerializeField] private Image bookPageImage;
    [SerializeField] private Button[] bookButtons;

    void OnEnable()
    {
        GameSettings.EnsureMenuInputReady();
        WireButtons();
        RefreshContinueButton();
    }

    void Awake()
    {
        ResolveReferences();

        if (canvasRoot != null && NeedsMenuRebuild())
            ApplyBuiltMenu(MainMenuUIBuilder.Build(canvasRoot));
        else
        {
            if (canvasRoot != null && settingsRoot == null)
                ApplyBuiltSettings(MainMenuUIBuilder.BuildSettingsOnly(canvasRoot));

            if (canvasRoot != null && controlsRoot == null)
                ApplyBuiltControls(MainMenuUIBuilder.BuildControlsOnly(canvasRoot));
        }

        WireButtons();
        RefreshContinueButton();
        RemoveLegacyButtons();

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

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (settingsRoot != null && settingsRoot.activeSelf)
        {
            CloseSettings();
            return;
        }

        if (controlsRoot != null && controlsRoot.activeSelf)
        {
            CloseControls();
            return;
        }

        if (achievementsRoot == null || !achievementsRoot.activeSelf)
            return;

        if (bookReaderRoot != null && bookReaderRoot.activeSelf)
            CloseBookView();
        else
            CloseAchievements();
    }

    void WireButtons()
    {
        BindButton(newGameButton, StartNewGame);
        BindButton(continueButton, ContinueGame);
        BindButton(achievementsButton, OpenAchievements);
        BindButton(settingsButton, OpenSettings);
        BindButton(controlsButton, OpenControls);
        BindButton(quitButton, QuitGame);
        BindButton(closeButton, OnAchievementsCloseClicked);
        BindButton(settingsCloseButton, OnSettingsCloseClicked);
        BindButton(controlsCloseButton, OnControlsCloseClicked);
        BindButton(leftArrowButton, ShowPreviousPage);
        BindButton(rightArrowButton, ShowNextPage);

        if (settingsButton != null)
            settingsButton.interactable = true;

        if (controlsButton != null)
            controlsButton.interactable = true;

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

    static void BindButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null || action == null)
            return;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    void RemoveLegacyButtons()
    {
        if (backMenuRoot == null)
            return;

        foreach (string legacyName in new[] { "Start", "Settings", "Exit" })
        {
            Transform legacy = backMenuRoot.Find(legacyName);
            if (legacy != null)
                Destroy(legacy.gameObject);
        }
    }

    void OnAchievementsCloseClicked()
    {
        if (bookReaderRoot != null && bookReaderRoot.activeSelf)
            CloseBookView();
        else
            CloseAchievements();
    }

    void RefreshContinueButton()
    {
        if (continueButton == null)
            return;

        continueButton.interactable = GameSaveManager.HasSave();
    }

    void StartNewGame()
    {
        if (sceneLoader != null)
            sceneLoader.LoadNewGame();
    }

    void ContinueGame()
    {
        if (!GameSaveManager.HasSave())
            return;

        if (sceneLoader != null)
        {
            sceneLoader.LoadContinueGame();
            return;
        }

        GameSaveManager.SetLoadSaveOnNextScene(true);
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneLoader.GetContinueSceneName());
    }

    void QuitGame()
    {
        GameSettings.ResetToDefaults();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
