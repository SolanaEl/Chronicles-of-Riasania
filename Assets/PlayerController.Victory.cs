using UnityEngine;
using TMPro;

public partial class PlayerController
{
    public void ShowVictoryScreen()
    {
        if (isDead || victorySequenceActive || gameOverMenuShown)
            return;

        victorySequenceActive = true;
        isDying = true;
        diedFromEdge = true;

        if (controller != null)
            controller.enabled = false;

        if (lostText != null)
        {
            lostText.text = VictoryMessage;
            lostText.gameObject.SetActive(true);
        }

        SetScreenAlpha(1f);
        SetTextAlpha(0f);
        textFadeTimer = 0f;
        blackWaitTimer = BLACK_SCREEN_WAIT;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void HandleVictorySequence()
    {
        float delta = Time.unscaledDeltaTime;
        blackWaitTimer += delta;

        if (blackWaitTimer >= BLACK_SCREEN_WAIT)
        {
            textFadeTimer += delta;
            textAlpha = Mathf.Clamp01(textFadeTimer / TEXT_FADE_DURATION);
            SetTextAlpha(textAlpha);

            if (textAlpha >= 1f)
                ShowGameOverMenuButton();
        }
    }
}
