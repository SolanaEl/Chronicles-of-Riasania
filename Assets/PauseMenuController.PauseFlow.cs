using System.Collections;
using UnityEngine;

public partial class PauseMenuController
{
    void OpenPause()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null && player.IsGameOver)
            return;

        if (isPaused)
            return;

        StartCoroutine(OpenPauseRoutine());
    }

    IEnumerator OpenPauseRoutine()
    {
        SetGameplayHudVisible(false);
        SetWorldPausePresentation(true);

        if (pauseToggleButton != null)
            pauseToggleButton.gameObject.SetActive(false);

        yield return null;
        yield return new WaitForEndOfFrame();

        CapturePauseBackdrop();

        isPaused = true;
        Time.timeScale = 0f;
        UnlockCursor();

        SetPlayerPaused(true);

        ShowPauseBlurLayer();

        DisablePauseDimOverlay();
        MakePauseMenuBlockerTransparent();

        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(true);

        menuScreens?.HideAllOverlays();
        ShowPausePanelButtons();
    }

    void ClosePause()
    {
        isPaused = false;
        Time.timeScale = 1f;
        LockCursorForGameplay();

        SetPlayerPaused(false);
        menuScreens?.HideAllOverlays();

        if (pauseMenuRoot != null)
            pauseMenuRoot.SetActive(false);

        HidePauseBlurLayer();

        if (pauseToggleButton != null)
            pauseToggleButton.gameObject.SetActive(true);

        SetGameplayHudVisible(true);
        SetWorldPausePresentation(false);
        ReleaseCapture();
    }

    void SaveGame()
    {
        GameSaveManager.SaveCurrentGame();
        ClosePause();
    }

    void ReturnToMainMenu()
    {
        isPaused = false;
        Time.timeScale = 1f;
        GameSettings.EnsureMenuInputReady();
        SetPlayerPaused(false);
        SetGameplayHudVisible(true);
        SetWorldPausePresentation(false);

        if (pauseToggleButton != null)
            pauseToggleButton.gameObject.SetActive(true);

        HidePauseBlurLayer();
        ReleaseCapture();

        if (sceneLoader != null)
            sceneLoader.LoadMainMenu();
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    void HidePausePanelButtons()
    {
        if (pauseMenuRoot == null)
            return;

        Transform panel = pauseMenuRoot.transform.Find("PausePanel");
        if (panel == null)
            return;

        Transform buttons = panel.Find("PauseButtons");
        if (buttons != null)
            buttons.gameObject.SetActive(false);
    }

    void ShowPausePanelButtons()
    {
        if (pauseMenuRoot == null)
            return;

        Transform panel = pauseMenuRoot.transform.Find("PausePanel");
        if (panel == null)
            return;

        Transform buttons = panel.Find("PauseButtons");
        if (buttons != null)
            buttons.gameObject.SetActive(true);

        if (pausePanelCloseButton != null)
            pausePanelCloseButton.transform.SetAsLastSibling();
    }

    void CacheWeaponShooting()
    {
        if (weaponShooting == null)
            weaponShooting = FindObjectOfType<WeaponShooting>(true);
    }

    void SetWorldPausePresentation(bool hideWorldView)
    {
        CacheWeaponShooting();
        if (weaponShooting != null)
            weaponShooting.SetPauseHidden(hideWorldView);
    }

    static void SetPlayerPaused(bool paused)
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
            player.SetGameplayPaused(paused);
    }
}
