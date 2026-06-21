using UnityEngine;
using UnityEngine.UI;

public partial class MenuScreensController
{
    public void OpenSettings()
    {
        if (settingsRoot == null)
            return;

        CloseAchievements();
        CloseControls();

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        settingsRoot.SetActive(true);
        hideParentUi?.Invoke();

        if (settingsPanelController != null)
            settingsPanelController.RefreshFromSaved();

        BringSettingsCloseButtonToFront();
        SetBlur(true);
    }

    public void CloseSettings()
    {
        if (settingsRoot == null)
            return;

        if (settingsPanelController != null)
            settingsPanelController.PersistToStorage();

        settingsRoot.SetActive(false);
        showParentUi?.Invoke();
        SetBlur(false);
    }

    public void OpenControls()
    {
        if (controlsRoot == null)
            return;

        CloseAchievements();
        CloseSettings();

        if (bookReaderRoot != null)
            bookReaderRoot.SetActive(false);

        controlsRoot.SetActive(true);
        hideParentUi?.Invoke();
        RefreshControlsContentSprite();
        BringControlsCloseButtonToFront();
        SetBlur(true);
    }

    public void CloseControls()
    {
        if (controlsRoot == null)
            return;

        controlsRoot.SetActive(false);
        showParentUi?.Invoke();
        SetBlur(false);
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

    void BringSettingsCloseButtonToFront()
    {
        if (settingsCloseButton != null)
            settingsCloseButton.transform.SetAsLastSibling();
    }

    void BringControlsCloseButtonToFront()
    {
        if (controlsCloseButton != null)
            controlsCloseButton.transform.SetAsLastSibling();
    }

    void SetBlur(bool enabled)
    {
        if (blurTargetGraphic == null)
            return;

        if (enabled)
        {
            if (blurMaterialInstance == null)
            {
                Shader blurShader = Shader.Find("UI/GaussianBlur");
                if (blurShader != null)
                    blurMaterialInstance = new Material(blurShader);
            }

            if (blurMaterialInstance != null)
            {
                blurMaterialInstance.SetFloat("_BlurSize", blurAmount);
                blurTargetGraphic.material = blurMaterialInstance;
            }
        }
        else
        {
            blurTargetGraphic.material = defaultMaterial;
        }
    }
}
