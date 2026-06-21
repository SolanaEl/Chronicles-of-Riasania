using System.Collections.Generic;
using UnityEngine;

public partial class ForestRisGenerator : MonoBehaviour
{
    [Header("Terrain")]
    public Terrain terrain;
    public int terrainSize = 513;
    public float terrainHeight = 50f;

    [Header("Generation")]
    public float grain = 0.5f;
    public float R = 1.0f;

    [Header("Terrain Layers")]
    public TerrainLayer earth;
    public TerrainLayer grass;
    public TerrainLayer foliage;

    [Header("Vegetation")]
    public GameObject bereza1;
    public GameObject bereza2;
    public GameObject trava;
    public GameObject kust;
    [Range(1, 100)] public float spawnChance = 10f;

    [Header("Kust")]
    public Material kustMaterial;
    public float kustBaseScale = 9.35f;
    [Range(1, 100)] public float kustSpawnChance = 26f;
    [Range(1f, 5f)] public float kustNearObjectChanceMultiplier = 2f;
    public float kustNearObjectDistance = 22f;
    public float kustMediumDistance = 50f;
    [Range(0.05f, 0.6f)] public float kustTerrainSink = 0.22f;
    [Range(0.4f, 2f)] public float kustScaleMin = 0.72f;
    [Range(0.4f, 2f)] public float kustScaleMax = 1.38f;

    [Header("Kamen")]
    public GameObject kamen1;
    public GameObject kamen2;
    public Material kamen1Material;
    public Material kamen2Material;
    public float kamenBaseScale = 9.35f;
    [Range(1, 100)] public float kamenSpawnChance = 14f;
    [Range(0.05f, 0.8f)] public float kamenTerrainSink = 0.38f;
    [Range(0f, 0.5f)] public float kamenHeightRaise = 0.22f;
    [Range(0.4f, 2f)] public float kamenScaleMin = 0.65f;
    [Range(0.4f, 2f)] public float kamenScaleMax = 1.45f;
    [Range(0.1f, 2f)] public float kamenNavPadding = 0.65f;

    [Header("Izba")]
    public GameObject izba;
    public Material izbaMaterial;
    public float izbaScale = 13.72f;
    [Range(0.05f, 0.35f)] public float izbaCenterRadius = 0.15f;
    [Range(1, 10)] public int maxIzbaCount = 10;
    public float minIzbaDistance = 45f;
    public float treeIzbaMargin = 5f;
    [Range(0.4f, 1f)] public float izbaColliderScale = 0.62f;
    [Range(0.5f, 5f)] public float izbaNavPadding = 3f;

    [Header("Performance")]
    [Tooltip("Шаг сетки травы — больше = меньше объектов")]
    public int travaSpawnStep = 8;
    [Tooltip("Шаг выборки деревьев — больше = меньше деревьев")]
    public int treeSampleStep = 10;
    [Tooltip("Шаг выборки кустов — больше = меньше кустов")]
    public int kustSampleStep = 7;
    public bool treeCastShadows = false;
    [SerializeField] float shadowDistance = 55f;
    [SerializeField] float lodBias = 0.55f;

    [Header("Tree Impostors")]
    [Tooltip("На дистанции деревья заменяются 2D-билбордами (2 quad = 4 tri)")]
    public bool useTreeImpostors = true;
    [Range(0.08f, 0.55f)] public float treeNearLodHeight = 0.32f;
    [Range(0.02f, 0.15f)] public float treeFarLodHeight = 0.06f;

    private float[,] heightMap;

    struct IzbaSpawnInfo
    {
        public Vector3 center;
        public float clearRadius;
    }

    private readonly List<IzbaSpawnInfo> izbaSpawns = new List<IzbaSpawnInfo>();
    private readonly List<Vector3> treeSpawnPositions = new List<Vector3>();
    private int ignoreNavMeshLayer = -1;
    private int smallObjectsLayer = 8;
    private int largeObjectsLayer = 9;
    private GameObject runtimeKustTemplate;

    public static bool IsWorldReady { get; private set; }
    public static int LastWorldSeed { get; private set; }

    void OnEnable()
    {
        IsWorldReady = false;
    }

    void Start()
    {
        IsWorldReady = false;

        QualitySettings.shadowDistance = shadowDistance;
        QualitySettings.lodBias = lodBias;

        if (terrain == null) terrain = GetComponent<Terrain>();

        ignoreNavMeshLayer = LayerMask.NameToLayer("IgnoreNavMesh");
        smallObjectsLayer = LayerMask.NameToLayer("SmallObjects");
        if (smallObjectsLayer < 0)
            smallObjectsLayer = 8;

        largeObjectsLayer = LayerMask.NameToLayer("LargeObjects");
        if (largeObjectsLayer < 0)
            largeObjectsLayer = 9;

        EnsureKustPrefab();
        EnsureKamenPrefabs();
        HideSceneSpawnTemplates();

        int seed = GameSaveManager.ConsumeWorldSeedForGeneration();
        if (seed == 0)
            seed = Random.Range(1, int.MaxValue);

        LastWorldSeed = seed;
        Random.InitState(seed);

        if (terrain != null)
            GenerateWorld();

        IsWorldReady = true;
    }

    public void GenerateWorld()
    {
        heightMap = new float[terrainSize, terrainSize];

        float c1 = Random.value;
        float c2 = Random.value;
        float c3 = Random.value;
        float c4 = Random.value;

        Divide(0, 0, terrainSize - 1, terrainSize - 1, c1, c2, c3, c4);

        ApplyToTerrain();
        ApplyTexturing();
        SpawnVegetation();
        BakeNavMesh();

        Vector3 terrainPosition = terrain.transform.position;
        float terrainWidth = terrain.terrainData.size.x;
        float terrainLength = terrain.terrainData.size.z;
        SpawnTrava(terrainPosition, terrainWidth, terrainLength);
    }
}
