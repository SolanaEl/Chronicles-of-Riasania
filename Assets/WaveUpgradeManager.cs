using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public partial class WaveUpgradeManager : MonoBehaviour
{
    public static WaveUpgradeManager Instance { get; private set; }

    public bool IsActive { get; private set; }

    [SerializeField] private float blurAmount = 4f;
    [SerializeField] private int blurPasses = 5;

    GameObject uiRoot;
    Button leftButton;
    Button rightButton;
    RawImage blurLayer;
    Color cachedBackdropTint = Color.white;
    Canvas upgradeCanvas;
    GraphicRaycaster upgradeRaycaster;
    Texture2D capturedScreenshot;
    Canvas gameplayCanvas;
    Transform gameplayCanvasRoot;
    GameObject pauseUiRoot;
    GraphicRaycaster pauseUiRaycaster;
    bool pauseUiWasActive;
    bool pauseRaycasterWasEnabled = true;
    bool choiceMade;
    Action leftAction;
    Action rightAction;

    bool uiBound;

    public static WaveUpgradeManager EnsureInstance()
    {
        if (Instance != null)
            return Instance;

        WaveUpgradeManager[] managers = FindObjectsOfType<WaveUpgradeManager>(true);
        foreach (WaveUpgradeManager manager in managers)
        {
            if (manager.gameObject.activeInHierarchy)
            {
                Instance = manager;
                return manager;
            }
        }

        GameObject systems = GameObject.Find("GameSystems");
        if (systems == null)
            systems = new GameObject("GameSystems");

        WaveUpgradeManager onSystems = systems.GetComponent<WaveUpgradeManager>();
        if (onSystems == null)
            onSystems = systems.AddComponent<WaveUpgradeManager>();

        return onSystems;
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        EnsureUi();
        HideUi();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        ReleaseCapture();
    }

    void LateUpdate()
    {
        if (!IsActive || choiceMade || !Input.GetMouseButtonDown(0))
            return;

        HandlePointerClick();
    }

    public IEnumerator PresentUpgradesForWave(int clearedWave)
    {
        if (clearedWave != 1 && clearedWave != 2)
            yield break;

        EnsureUi();
        yield return PresentChoice(clearedWave);
    }

    IEnumerator PresentChoice(int clearedWave)
    {
        EnsureUi();
        if (uiRoot == null || leftButton == null || rightButton == null)
        {
            Debug.LogWarning("WaveUpgradeUI не найден на Canvas.");
            yield break;
        }

        choiceMade = false;
        IsActive = true;

        ConfigureCardsForWave(clearedWave);
        PrepareGameplayForChoice();

        yield return null;
        yield return new WaitForEndOfFrame();

        CacheBackdropFromHierarchy();
        CaptureBackdrop();
        ShowUi();

        while (!choiceMade)
            yield return null;

        HideUi();
        RestoreGameplayAfterChoice();
        IsActive = false;
    }

    void ChooseUpgrade(Action action)
    {
        if (!IsActive || choiceMade || action == null)
            return;

        action();
        CompleteChoice();
    }

    void CompleteChoice()
    {
        if (choiceMade)
            return;

        choiceMade = true;
    }

    void PrepareGameplayForChoice()
    {
        HidePauseUi();
        FixGameplayCanvas();
        EnsureEventSystem();

        if (PlayerController.Instance != null)
            PlayerController.Instance.SetGameplayPaused(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void RestoreGameplayAfterChoice()
    {
        RestorePauseUi();
        ReleaseCapture();

        if (PlayerController.Instance != null)
            PlayerController.Instance.SetGameplayPaused(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void HidePauseUi()
    {
        pauseUiRoot = GameObject.Find("PauseUI");
        if (pauseUiRoot == null)
            return;

        pauseUiWasActive = pauseUiRoot.activeSelf;
        pauseUiRaycaster = pauseUiRoot.GetComponent<GraphicRaycaster>();
        pauseRaycasterWasEnabled = pauseUiRaycaster == null || pauseUiRaycaster.enabled;

        if (pauseUiRaycaster != null)
            pauseUiRaycaster.enabled = false;

        pauseUiRoot.SetActive(false);
    }

    void RestorePauseUi()
    {
        if (pauseUiRoot == null)
            return;

        if (pauseUiRaycaster != null)
            pauseUiRaycaster.enabled = pauseRaycasterWasEnabled;

        pauseUiRoot.SetActive(pauseUiWasActive);
        pauseUiRoot = null;
        pauseUiRaycaster = null;
    }
}
