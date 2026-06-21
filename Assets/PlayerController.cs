using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public partial class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float mouseSensitivity = 2f;

    [Header("Components")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private CharacterController controller;

    [Header("Health")]
    [SerializeField] private float maxHealth = 2000f;
    [SerializeField] private BloodVignette bloodVignette;
    private float currentHealth;

    [Header("Map Edge UI")]
    [SerializeField] private Terrain terrain;
    [SerializeField] private Image darknessOverlay;
    [SerializeField] private TMP_Text lostText;
    [SerializeField] private float warningDistance = 40f;
    [SerializeField] private float fadeSpeed = 0.8f;

    [Header("Death")]
    [SerializeField] private Image deathOverlay;
    [SerializeField] private TMP_Text deathText;
    [SerializeField] private float deathFadeSpeed = 1.5f;
    [SerializeField] private float cameraFallSpeed = 3f;

    [Header("Game Over")]
    [SerializeField] private Button gameOverToMenuButton;
    [SerializeField] private float gameOverMenuButtonOffsetY = -140f;

    private float currentAlpha = 0f;
    private float textAlpha = 0f;
    private float blackWaitTimer = 0f;
    private float textFadeTimer = 0f;
    private bool isDying = false;
    private bool edgeSequenceActive = false;
    private float minX, maxX, minZ, maxZ;

    private bool isDead = false;
    private float deathAlpha = 0f;
    private bool diedFromEdge;
    private bool victorySequenceActive;
    private bool gameOverMenuShown;
    private SceneLoader sceneLoader;

    private const float BLACK_SCREEN_WAIT = 0f;
    private const float TEXT_FADE_DURATION = 1.5f;
    private const string LostInForestMessage = "ВЫ ПОТЕРЯЛИСЬ В ЛЕСУ...";
    private const string VictoryMessage = "ВЫ ПОБЕДИЛИ СИЛЫ ЗЛА!";

    public static PlayerController Instance { get; private set; }

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public bool IsGameOver => isDead || victorySequenceActive || gameOverMenuShown;
    public bool IsGameplayPaused => gameplayPaused;
    public float MapEdgeMargin => Mathf.Max(warningDistance + 5f, 15f);

    private Vector3 velocity;
    private float xRotation = 0f;
    private bool gameplayPaused;
    private float skillCooldownReduction;

    public float SkillCooldownReduction => skillCooldownReduction;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        if (controller == null) controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        if (bloodVignette == null) bloodVignette = GetComponent<BloodVignette>();

        if (terrain == null) terrain = FindObjectOfType<Terrain>();

        RefreshMapBounds();

        SetScreenAlpha(0f);
        SetTextAlpha(0f);
        SetDeathUIAlpha(0f);
        EnsureGameOverMenuButton();
        HideGameOverMenuButton();

        if (sceneLoader == null)
            sceneLoader = FindObjectOfType<SceneLoader>();

        currentHealth = maxHealth;
        SetMouseSensitivity(GameSettings.GetMouseSensitivity());
        ApplySkillCooldownReduction();
    }

    public void SetMouseSensitivity(float sensitivity)
    {
        mouseSensitivity = Mathf.Max(0.05f, sensitivity);
    }

    public void AddMoveSpeed(float amount)
    {
        moveSpeed = Mathf.Max(1f, moveSpeed + amount);
    }

    public void AddMaxHealth(float amount)
    {
        if (amount <= 0f)
            return;

        maxHealth += amount;
        currentHealth += amount;
    }

    public void RegisterSkillCooldownUpgrade(float seconds)
    {
        if (seconds <= 0f)
            return;

        skillCooldownReduction += seconds;
    }

    public void ReduceSkillCooldowns(float seconds)
    {
        if (seconds <= 0f)
            return;

        skillCooldownReduction += seconds;
        ApplySkillCooldownReduction();
    }

    void ApplySkillCooldownReduction()
    {
        DashSkill[] dashes = GetComponents<DashSkill>();
        if (dashes.Length == 0)
            dashes = FindObjectsOfType<DashSkill>();

        foreach (DashSkill dash in dashes)
            dash.ApplyCooldownBonusFromPlayer();

        WeaponShooting[] weapons = GetComponentsInChildren<WeaponShooting>(true);
        if (weapons.Length == 0)
        {
            WeaponShooting weapon = FindObjectOfType<WeaponShooting>();
            if (weapon != null)
                weapons = new[] { weapon };
        }

        foreach (WeaponShooting weapon in weapons)
            weapon.ApplyReloadBonusFromPlayer();
    }

    void Update()
    {
        if (gameplayPaused)
        {
            GameMusic.SetRunActive(false);
            return;
        }

        if (victorySequenceActive)
        {
            GameMusic.SetRunActive(false);
            HandleVictorySequence();
            return;
        }

        if (isDead)
        {
            GameMusic.SetRunActive(false);
            HandleDeathSequence();
            return;
        }

        if (!isDying)
        {
            HandleMouseLook();
            HandleMovement();
        }
        else
        {
            GameMusic.SetRunActive(false);
        }

        CheckMapEdge();
    }

    public void SetGameplayPaused(bool paused)
    {
        gameplayPaused = paused;
    }

    void HandleMouseLook()
    {
        float sensitivity = GameSettings.GetMouseSensitivity();
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, transform.localEulerAngles.y, 0f);

        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.identity;
    }

    void HandleMovement()
    {
        if (controller == null || !controller.enabled)
            return;

        DashSkill dashSkill = GetComponent<DashSkill>();
        if (dashSkill != null && dashSkill.IsDashing)
        {
            GameMusic.SetRunActive(false);
            return;
        }

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        move.y = 0f;

        if (move.magnitude > 1f) move.Normalize();

        move *= moveSpeed;

        bool isRunning = controller.isGrounded
            && (Mathf.Abs(moveX) > 0.05f || Mathf.Abs(moveZ) > 0.05f);
        GameMusic.SetRunActive(isRunning);

        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;

        controller.Move((move + new Vector3(0, velocity.y, 0)) * Time.deltaTime);
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0f);
        if (bloodVignette != null) bloodVignette.ShowBlood();
        if (currentHealth <= 0f) Die();
    }

    public void Heal(float amount)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }
}
