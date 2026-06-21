using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public partial class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float minSpawnDistance = 50f;
    [SerializeField] private float maxSpawnDistance = 120f;

    [Header("Wave Settings")]
    [SerializeField] private int[] enemiesPerWave = { 2, 4, 6 };
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float waveBreakTime = 5f;
    [SerializeField] private float upgradeChoiceDelay = 1f;

    [Header("Enemy stats per wave")]
    [SerializeField] private int baseEnemyHealth = 1500;
    [SerializeField] private int healthPerWave = 500;
    [SerializeField] private int baseEnemyDamage = 250;
    [SerializeField] private int damagePerWave = 100;

    private int currentWave;
    private List<Enemy> activeEnemies = new List<Enemy>();
    private bool waveInProgress;
    private int enemiesLeftToSpawn;
    private Coroutine spawnWaveCoroutine;
    private GameObject spawnTemplate;

    void Awake()
    {
        PrepareSpawnTemplate();
    }

    void PrepareSpawnTemplate()
    {
        if (enemyPrefab == null)
            return;

        if (enemyPrefab.scene.IsValid())
        {
            enemyPrefab.SetActive(false);
            spawnTemplate = Instantiate(enemyPrefab, transform);
            spawnTemplate.name = "EnemySpawnTemplate";
            spawnTemplate.SetActive(false);
        }
        else
        {
            spawnTemplate = enemyPrefab;
        }
    }

    void Start()
    {
        if (playerTransform == null)
        {
            playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (playerTransform == null)
                playerTransform = GameObject.Find("player")?.transform;
        }

        EnsureManagers();

        if (spawnTemplate == null || playerTransform == null)
            return;

        if (GameSaveManager.IsAwaitingSceneLoad)
        {
            StartCoroutine(BeginAfterSaveLoad());
            return;
        }

        StartCoroutine(BeginWhenWorldReady());
    }

    void EnsureManagers()
    {
        if (GameHUD.Instance == null && FindObjectOfType<GameHUD>() == null)
        {
            GameObject hud = new GameObject("GameHUD");
            hud.AddComponent<GameHUD>();
        }

        if (WaveUpgradeManager.Instance == null && FindObjectOfType<WaveUpgradeManager>() == null)
            WaveUpgradeManager.EnsureInstance();
    }
}
