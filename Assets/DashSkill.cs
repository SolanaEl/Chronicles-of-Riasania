using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(CharacterController))]
public partial class DashSkill : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI cooldownText;

    [SerializeField] private float dashForce = 30f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 5f;

    private float cooldownReduction;
    private bool permanentCooldownApplied;

    private CharacterController controller;
    private Transform playerTransform;
    private bool isDashing;
    private float dashTimer;
    private float cooldownTimer;
    private Vector3 dashDir;

    public bool IsDashing => isDashing;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerTransform = transform;
        SyncCooldownReductionFromPlayer();
        UpdateUI();
    }

    void SyncCooldownReductionFromPlayer()
    {
        ApplyCooldownBonusFromPlayer();
    }

    void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (controller != null && controller.enabled)
                controller.Move(dashDir * dashForce * Time.deltaTime);

            if (dashTimer <= 0f)
            {
                isDashing = false;
                cooldownTimer = GetEffectiveCooldown();
            }
        }
        else if (Input.GetKeyDown(KeyCode.Space) && cooldownTimer <= 0f
            && controller != null && controller.enabled
            && !GameSaveManager.IsAwaitingSceneLoad
            && !IsGameplayBlocked())
        {
            StartDash();
        }

        UpdateUI();
    }

    void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;

        dashDir = playerTransform.forward;
        dashDir.y = 0f;
        dashDir.Normalize();
    }

    static bool IsGameplayBlocked()
    {
        if (PlayerController.Instance != null && PlayerController.Instance.IsGameplayPaused)
            return true;

        if (WaveUpgradeManager.Instance != null && WaveUpgradeManager.Instance.IsActive)
            return true;

        return false;
    }
}
