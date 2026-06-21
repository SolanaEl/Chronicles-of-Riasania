using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class PauseMenuController : MonoBehaviour
{
    public static PauseMenuController Instance { get; private set; }

    public Button PauseToggleButton => pauseToggleButton;

    [SerializeField] private float blurAmount = 4f;
    [SerializeField] private int blurPasses = 5;
    [SerializeField] private Color pauseBackdropTint = Color.white;
    [SerializeField] private SceneLoader sceneLoader;

    RawImage pauseBlurLayer;
    Button pauseToggleButton;
    GameObject pauseMenuRoot;
    Button pausePanelCloseButton;
    Button saveButton;
    Button achievementsButton;
    Button settingsButton;
    Button controlsButton;
    Button toMenuButton;
    MenuScreensController menuScreens;
    Transform pauseUiRootTransform;

    Texture2D capturedScreenshot;
    Canvas gameplayCanvas;
    readonly List<Transform> hiddenHudRoots = new List<Transform>();
    WeaponShooting weaponShooting;
    bool isPaused;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        if (sceneLoader == null)
            sceneLoader = FindObjectOfType<SceneLoader>();

        EnsurePauseUi();
        CacheWeaponShooting();
    }

    void Start()
    {
        EnsurePauseBlurLayer();
        FixGameplayCanvas();
        FixPauseCanvasMode();
        WireButtons();
    }

    void LateUpdate()
    {
        if (isPaused)
            return;

        if (PlayerController.Instance != null && PlayerController.Instance.IsGameOver)
            return;

        UpdateCursorForPauseButton();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        ReleaseCapture();
    }

    void Update()
    {
        if (!isPaused)
        {
            if (WaveUpgradeManager.Instance != null && WaveUpgradeManager.Instance.IsActive)
                return;

            if (PlayerController.Instance == null || !PlayerController.Instance.IsGameOver)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
                    OpenPause();
            }

            return;
        }

        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (menuScreens != null && menuScreens.HandleEscape())
            return;

        ClosePause();
    }

    void WireButtons()
    {
        BindButton(pauseToggleButton, TogglePause);
        BindButton(pausePanelCloseButton, ClosePause);
        BindButton(saveButton, SaveGame);
        BindButton(achievementsButton, () => menuScreens?.OpenAchievements());
        BindButton(settingsButton, () => menuScreens?.OpenSettings());
        BindButton(controlsButton, () => menuScreens?.OpenControls());
        BindButton(toMenuButton, ReturnToMainMenu);
    }

    void TogglePause()
    {
        if (isPaused)
            ClosePause();
        else
            OpenPause();
    }

    static void BindButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null || action == null)
            return;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }
}
