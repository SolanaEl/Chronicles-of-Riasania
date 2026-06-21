using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Unity.AI.Navigation;

public partial class ForestRisGenerator
{
    Vector3 GetWorldPosition(Vector3 terrainPosition, float terrainWidth, float terrainLength, float normalizedX, float normalizedZ)
    {
        float worldX = terrainPosition.x + normalizedX * terrainWidth;
        float worldZ = terrainPosition.z + normalizedZ * terrainLength;
        Vector3 samplePos = new Vector3(worldX, terrainPosition.y + terrainHeight, worldZ);
        float worldY = terrain.SampleHeight(samplePos);
        return new Vector3(worldX, worldY, worldZ);
    }

    void EnsureKamenNavBlocker(GameObject obj)
    {
        if (!TryGetRendererBounds(obj, out Bounds bounds))
            return;

        AddNavMeshCarveObstacle(bounds, kamenNavPadding);
    }

    void AddNavMeshCarveObstacle(Bounds worldBounds, float paddingXZ)
    {
        Vector3 center = worldBounds.center;
        float groundY = terrain.SampleHeight(new Vector3(center.x, 0f, center.z));

        Vector3 size = worldBounds.size;
        size.x = Mathf.Max(size.x + paddingXZ * 2f, 0.75f);
        size.z = Mathf.Max(size.z + paddingXZ * 2f, 0.75f);
        size.y = Mathf.Max(size.y + 0.5f, 2.5f);

        Vector3 obstaclePos = new Vector3(center.x, groundY + size.y * 0.5f, center.z);

        GameObject navBlocker = new GameObject("NavObstacle");
        navBlocker.layer = 0;
        navBlocker.transform.SetParent(transform, true);
        navBlocker.transform.position = obstaclePos;
        navBlocker.transform.rotation = Quaternion.identity;

        NavMeshObstacle obstacle = navBlocker.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.center = Vector3.zero;
        obstacle.size = size;
        obstacle.carving = true;
        obstacle.carveOnlyStationary = true;
        obstacle.carvingMoveThreshold = 0.1f;
    }

    static bool TryGetRendererBounds(GameObject obj, out Bounds bounds)
    {
        bounds = new Bounds(obj.transform.position, Vector3.zero);
        bool hasBounds = false;

        foreach (Renderer renderer in obj.GetComponentsInChildren<Renderer>(true))
        {
            if (!hasBounds)
            {
                bounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        return hasBounds;
    }

    static void SetLayerRecursively(GameObject obj, int layer)
    {
        if (obj == null || layer < 0)
            return;

        obj.layer = layer;

        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    static void SetShadowCastingOffRecursively(GameObject obj)
    {
        ApplyRendererLightingSettings(obj, castShadows: false, receiveShadows: false);
    }

    static void ApplyRendererLightingSettings(GameObject obj, bool castShadows, bool receiveShadows)
    {
        if (obj == null)
            return;

        foreach (Renderer renderer in obj.GetComponentsInChildren<Renderer>(true))
        {
            renderer.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.receiveShadows = receiveShadows;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            EnableGpuInstancing(renderer);
        }
    }

    static void EnableGpuInstancing(Renderer renderer)
    {
        Material[] materials = renderer.sharedMaterials;
        for (int i = 0; i < materials.Length; i++)
        {
            Material material = materials[i];
            if (material != null && !material.enableInstancing)
                material.enableInstancing = true;
        }
    }

    void ApplySmallObjectSpawnSettings(GameObject obj)
    {
        SetLayerRecursively(obj, smallObjectsLayer);
        SetShadowCastingOffRecursively(obj);
    }

    void ApplyTreeSpawnSettings(GameObject obj)
    {
        SetLayerRecursively(obj, largeObjectsLayer);
        ApplyRendererLightingSettings(obj, treeCastShadows, receiveShadows: true);

        if (useTreeImpostors)
        {
            TreeImpostorUtility.SetupImpostorLod(
                obj,
                treeNearLodHeight,
                treeFarLodHeight,
                largeObjectsLayer,
                treeCastShadows);
        }
    }

    void SpawnPrefab(GameObject prefabToSpawn, Vector3 pos, bool isTree, bool ignoreNavMesh = false)
    {
        Quaternion rotation;

        if (isTree)
        {
            float randomDepth = Random.Range(-0.2f, -0.8f);
            pos.y += randomDepth;
            float randomTiltX = Random.Range(-7f, 7f);
            float randomRotationY = Random.Range(0f, 360f);
            float randomTiltZ = Random.Range(-7f, 7f);
            rotation = Quaternion.Euler(randomTiltX, randomRotationY, randomTiltZ);
        }
        else
        {
            rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        }

        GameObject obj = Instantiate(prefabToSpawn, pos, rotation);
        obj.SetActive(true);
        obj.transform.SetParent(transform);

        if (isTree)
            ApplyTreeSpawnSettings(obj);
        else if (ignoreNavMesh)
            ApplySmallObjectSpawnSettings(obj);
    }

    void HideSceneSpawnTemplates()
    {
        HideIfSceneObject(bereza1);
        HideIfSceneObject(bereza2);
        HideIfSceneObject(trava);
        HideIfSceneObject(kust);
        HideIfSceneObject(kamen1);
        HideIfSceneObject(kamen2);
    }

    static void HideIfSceneObject(GameObject obj)
    {
        if (obj != null && obj.scene.IsValid())
            obj.SetActive(false);
    }
}
