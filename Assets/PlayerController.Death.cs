using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public partial class PlayerController
{
    void HandleDeathSequence()
    {
        if (diedFromEdge)
        {
            ShowGameOverMenuButton();
            return;
        }

        deathAlpha = Mathf.Lerp(deathAlpha, 1f, Time.deltaTime * deathFadeSpeed);
        SetDeathUIAlpha(deathAlpha);

        if (cameraTransform != null && terrain != null)
        {
            float targetY = terrain.transform.position.y + 2f;
            Vector3 targetPos = new Vector3(transform.position.x, targetY, transform.position.z);
            cameraTransform.position = Vector3.Lerp(cameraTransform.position, targetPos, Time.deltaTime * cameraFallSpeed);
            cameraTransform.rotation = Quaternion.Lerp(cameraTransform.rotation, Quaternion.Euler(90f, 0f, 0f), Time.deltaTime * cameraFallSpeed);
        }

        if (deathAlpha >= 0.95f)
            ShowGameOverMenuButton();
    }

    void SetDeathUIAlpha(float alpha)
    {
        if (deathOverlay != null && !diedFromEdge)
        {
            Color c = deathOverlay.color;
            c.a = Mathf.Clamp01(alpha);
            deathOverlay.color = c;
        }

        if (deathText != null && !diedFromEdge)
        {
            Color c = deathText.color;
            c.a = Mathf.Clamp01(alpha);
            deathText.color = c;
        }
    }

    void DieFromEdge()
    {
        isDying = true;
        diedFromEdge = true;
        Die();
        ShowGameOverMenuButton();
    }

    private void Die()
    {
        isDead = true;
        if (controller != null) controller.enabled = false;

        if (!diedFromEdge)
        {
            SetTextAlpha(0f);
            if (lostText != null)
                lostText.gameObject.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void EnsureGameOverMenuButton()
    {
        if (gameOverToMenuButton != null)
            return;

        Transform parent = GetGameOverUiParent();
        if (parent == null)
            return;

        Transform existing = parent.Find("GameOverToMenuButton");
        if (existing != null)
        {
            gameOverToMenuButton = existing.GetComponent<Button>();
            ApplyGameOverButtonSize(existing.GetComponent<RectTransform>());
            if (gameOverToMenuButton != null)
                BindGameOverMenuButton();
            return;
        }

        Sprite sprite = MenuSpriteLoader.LoadGameMenu("\u0432\u043c\u0435\u043d\u044e1");
        Vector2 size = GetGameOverButtonSize(sprite);

        GameObject buttonObject = new GameObject(
            "GameOverToMenuButton",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));
        buttonObject.layer = parent.gameObject.layer;
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, gameOverMenuButtonOffsetY);
        rect.sizeDelta = size;

        Image image = buttonObject.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = true;
        image.type = Image.Type.Simple;

        gameOverToMenuButton = buttonObject.GetComponent<Button>();
        gameOverToMenuButton.targetGraphic = image;
        gameOverToMenuButton.transition = Selectable.Transition.ColorTint;

        ColorBlock colors = gameOverToMenuButton.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.75f);
        gameOverToMenuButton.colors = colors;

        BindGameOverMenuButton();
        buttonObject.SetActive(false);
    }

    Transform GetGameOverUiParent()
    {
        if (lostText != null)
            return lostText.transform.parent;

        if (deathText != null)
            return deathText.transform.parent;

        GameObject canvasObject = GameObject.Find("Canvas");
        return canvasObject != null ? canvasObject.transform : null;
    }

    void BindGameOverMenuButton()
    {
        if (gameOverToMenuButton == null)
            return;

        gameOverToMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        gameOverToMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    void HideGameOverMenuButton()
    {
        if (gameOverToMenuButton != null)
            gameOverToMenuButton.gameObject.SetActive(false);

        gameOverMenuShown = false;
    }

    void ShowGameOverMenuButton()
    {
        if (gameOverMenuShown)
            return;

        gameOverMenuShown = true;
        EnsureGameOverMenuButton();

        if (gameOverToMenuButton == null)
            return;

        EnsureGameplayCanvasInteractive();

        RectTransform buttonRect = gameOverToMenuButton.GetComponent<RectTransform>();
        ApplyGameOverButtonSize(buttonRect);
        ConfigureGameOverUiForInput();
        GameSettings.EnsureMenuInputReady();
        Time.timeScale = 1f;

        gameOverToMenuButton.interactable = true;
        gameOverToMenuButton.gameObject.SetActive(true);
        gameOverToMenuButton.transform.SetAsLastSibling();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (PauseMenuController.Instance != null)
            PauseMenuController.Instance.PrepareForGameOverScreen();
    }

    void EnsureGameplayCanvasInteractive()
    {
        Canvas canvas = lostText != null
            ? lostText.GetComponentInParent<Canvas>()
            : GetGameOverUiParent()?.GetComponent<Canvas>();

        if (canvas == null)
            return;

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        if (canvasRect != null && canvasRect.localScale == Vector3.zero)
            canvasRect.localScale = Vector3.one;

        canvas.overrideSorting = true;
        canvas.sortingOrder = 300;
    }

    static Vector2 GetGameOverButtonSize(Sprite sprite)
    {
        return sprite != null
            ? sprite.rect.size * MainMenuUIBuilder.GameOverMenuButtonScale
            : new Vector2(1040f, 144f);
    }

    void ApplyGameOverButtonSize(RectTransform rect)
    {
        if (rect == null)
            return;

        Image image = rect.GetComponent<Image>();
        Sprite sprite = image != null ? image.sprite : null;
        if (sprite == null)
            sprite = MenuSpriteLoader.LoadGameMenu("\u0432\u043c\u0435\u043d\u044e1");

        rect.sizeDelta = GetGameOverButtonSize(sprite);
    }

    void ConfigureGameOverUiForInput()
    {
        if (lostText != null)
            lostText.raycastTarget = false;

        if (deathText != null)
            deathText.raycastTarget = false;

        if (deathOverlay != null)
            deathOverlay.raycastTarget = false;

        if (darknessOverlay != null)
            darknessOverlay.raycastTarget = false;
    }

    void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        GameSettings.EnsureMenuInputReady();

        if (sceneLoader != null)
            sceneLoader.LoadMainMenu();
        else
            SceneManager.LoadScene("MainMenu");
    }
}
