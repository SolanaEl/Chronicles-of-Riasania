using UnityEngine;
using UnityEngine.UI;

public partial class MainMenuController
{
    void OpenSettings()
    {
        if (settingsRoot == null)
            return;

        if (achievementsRoot != null)
            achievementsRoot.SetActive(false);

        if (controlsRoot != null)
            controlsRoot.SetActive(false);

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        settingsRoot.SetActive(true);

        if (menuButtonsRoot != null)
            menuButtonsRoot.SetActive(false);

        if (settingsPanelController != null)
            settingsPanelController.RefreshFromSaved();

        BringSettingsCloseButtonToFront();
        SetBlur(true);
    }

    void OnSettingsCloseClicked()
    {
        CloseSettings();
    }

    void CloseSettings()
    {
        if (settingsRoot == null)
            return;

        if (settingsPanelController != null)
            settingsPanelController.PersistToStorage();

        settingsRoot.SetActive(false);

        if (menuButtonsRoot != null)
            menuButtonsRoot.SetActive(true);

        SetBlur(false);
    }

    void BringSettingsCloseButtonToFront()
    {
        if (settingsCloseButton != null)
            settingsCloseButton.transform.SetAsLastSibling();
    }

    void OpenControls()
    {
        if (controlsRoot == null)
            return;

        if (achievementsRoot != null)
            achievementsRoot.SetActive(false);

        if (settingsRoot != null)
            settingsRoot.SetActive(false);

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        controlsRoot.SetActive(true);

        if (menuButtonsRoot != null)
            menuButtonsRoot.SetActive(false);

        RefreshControlsContentSprite();
        BringControlsCloseButtonToFront();
        SetBlur(true);
    }

    void OnControlsCloseClicked()
    {
        CloseControls();
    }

    void CloseControls()
    {
        if (controlsRoot == null)
            return;

        controlsRoot.SetActive(false);

        if (menuButtonsRoot != null)
            menuButtonsRoot.SetActive(true);

        SetBlur(false);
    }

    void BringControlsCloseButtonToFront()
    {
        if (controlsCloseButton != null)
            controlsCloseButton.transform.SetAsLastSibling();
    }

    void RefreshControlsContentSprite()
    {
        if (controlsContentImage == null)
            return;

        Sprite sprite = MenuSpriteLoader.LoadControlsContent();
        if (sprite == null)
            return;

        controlsContentImage.sprite = sprite;
        controlsContentImage.preserveAspect = true;
    }
}
