using UnityEngine;

public partial class PlayerController
{
    public GameSaveData CreateSaveData()
    {
        Vector3 cameraLocalPos = cameraTransform != null
            ? cameraTransform.localPosition
            : Vector3.zero;

        return new GameSaveData
        {
            posX = transform.position.x,
            posY = transform.position.y,
            posZ = transform.position.z,
            rotY = transform.localEulerAngles.y,
            cameraPitch = xRotation,
            cameraLocalPosX = cameraLocalPos.x,
            cameraLocalPosY = cameraLocalPos.y,
            cameraLocalPosZ = cameraLocalPos.z,
            health = currentHealth
        };
    }

    public void ApplySaveData(GameSaveData data)
    {
        if (data == null)
            return;

        if (controller == null)
            controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        xRotation = Mathf.Clamp(data.cameraPitch, -90f, 90f);

        if (cameraTransform != null)
        {
            cameraTransform.localPosition = new Vector3(
                data.cameraLocalPosX,
                data.cameraLocalPosY,
                data.cameraLocalPosZ);
            cameraTransform.localRotation = Quaternion.identity;
        }

        transform.position = new Vector3(data.posX, data.posY, data.posZ);
        transform.rotation = Quaternion.Euler(0f, data.rotY, 0f);

        currentHealth = Mathf.Clamp(data.health, 0f, maxHealth);
        isDead = false;
        isDying = false;
        edgeSequenceActive = false;
        diedFromEdge = false;
        victorySequenceActive = false;
        gameOverMenuShown = false;
        deathAlpha = 0f;
        currentAlpha = 0f;
        textAlpha = 0f;
        textFadeTimer = 0f;
        blackWaitTimer = 0f;
        velocity = Vector3.zero;
        gameplayPaused = false;

        SetDeathUIAlpha(0f);
        SetScreenAlpha(0f);
        SetTextAlpha(0f);
        if (lostText != null)
        {
            lostText.text = LostInForestMessage;
            lostText.gameObject.SetActive(true);
        }

        HideGameOverMenuButton();

        if (controller != null)
            controller.enabled = true;

        SetMouseSensitivity(GameSettings.GetMouseSensitivity());
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
