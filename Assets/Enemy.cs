using UnityEngine;
using UnityEngine.AI;
using System;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public partial class Enemy : MonoBehaviour
{
    public event Action<Enemy> OnDeath;

    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private int damage = 250;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float minSpeed = 8f;
    [SerializeField] private float maxSpeed = 15f;
    [SerializeField] private float maxHealth = 1500f;
    [SerializeField] private EnemyHealthBar healthBar;
    [SerializeField] private float navSampleRadius = 120f;
    [SerializeField] private float destinationUpdateDistance = 1.5f;

    private Transform playerTarget;
    private Animator animator;
    private NavMeshAgent agent;
    private float lastAttackTime;
    private float currentHealth;
    private int currentDamage;
    private bool isDead;
    private bool isAttacking;
    private bool saveStateApplied;
    private EnemySaveState pendingSaveState;
    private Vector3 lastChaseDestination;

    public bool IsDead => isDead;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        if (saveStateApplied && pendingSaveState != null)
            StartCoroutine(StartFromSave());
        else
            StartFresh();
    }

    void StartFresh()
    {
        ConfigureAgent();

        if (agent != null)
            agent.speed = UnityEngine.Random.Range(minSpeed, maxSpeed);

        currentHealth = maxHealth;
        currentDamage = damage;
        RefreshHealthBar();
        BindHealthBarTarget();
        StartCoroutine(ActivateNavigationNextFrame());
    }

    IEnumerator ActivateNavigationNextFrame()
    {
        yield return WaitForNavMeshReady();
        ResumeNavigation();
    }

    IEnumerator StartFromSave()
    {
        EnemySaveState state = pendingSaveState;
        pendingSaveState = null;

        yield return WaitForNavMeshReady();

        ApplyPendingSaveState(state);
        ConfigureAgent();
        ResumeNavigation();
        BindHealthBarTarget();
    }

    static IEnumerator WaitForNavMeshReady()
    {
        float timeout = 10f;
        while (timeout > 0f)
        {
            if (ForestRisGenerator.IsWorldReady)
                break;

            if (UnityEngine.Object.FindObjectOfType<ForestRisGenerator>() == null)
                break;

            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }

        yield return null;
    }
}
