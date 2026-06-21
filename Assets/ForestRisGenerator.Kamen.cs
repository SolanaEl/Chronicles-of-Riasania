using UnityEngine;

public partial class ForestRisGenerator
{
    void SpawnKamen(Vector3 terrainPosition, float terrainWidth, float terrainLength)
    {
        EnsureKamenPrefabs();

        if (!HasKamenPrefab())
            return;

        const int step = 6;
        int samples = (terrainSize / step) * (terrainSize / step);

        for (int i = 0; i < samples; i++)
        {
            if (Random.value * 100f >= kamenSpawnChance)
                continue;

            int x = Random.Range(0, terrainSize);
            int z = Random.Range(0, terrainSize);

            float normalizedX = (float)x / (terrainSize - 1);
            float normalizedZ = (float)z / (terrainSize - 1);
            Vector3 pos = GetWorldPosition(terrainPosition, terrainWidth, terrainLength, normalizedX, normalizedZ);

            pos.x += Random.Range(-2.5f, 2.5f);
            pos.z += Random.Range(-2.5f, 2.5f);

            if (IsInsideIzbaClearZone(pos))
                continue;

            float h = heightMap[x, z];
            if (h < 0.28f || h >= 0.92f)
                continue;

            pos.y = terrain.SampleHeight(pos);
            SpawnKamenPrefab(pos);
        }
    }

    void SpawnKamenPrefab(Vector3 pos)
    {
        GameObject prefab = PickKamenPrefab();
        if (prefab == null)
            return;

        float heightOffset = Random.Range(-kamenTerrainSink, kamenHeightRaise);
        pos.y += heightOffset;

        Vector3 templateEuler = prefab.transform.eulerAngles;
        Quaternion rotation = Quaternion.Euler(
            templateEuler.x,
            Random.Range(0f, 360f),
            templateEuler.z);

        GameObject obj = Instantiate(prefab, pos, rotation);
        obj.SetActive(true);
        obj.transform.SetParent(transform);

        float variation = Random.Range(kamenScaleMin, kamenScaleMax);
        Vector3 templateScale = prefab.transform.localScale;
        obj.transform.localScale = new Vector3(
            templateScale.x * variation * Random.Range(0.9f, 1.1f),
            templateScale.y * variation * Random.Range(0.82f, 1.18f),
            templateScale.z * variation * Random.Range(0.9f, 1.1f));

        ApplyKamenMaterial(obj, prefab);

        ApplyRendererLightingSettings(obj, castShadows: false, receiveShadows: false);

        if (ignoreNavMeshLayer >= 0)
            SetLayerRecursively(obj, ignoreNavMeshLayer);

        EnsureKamenNavBlocker(obj);
    }

    GameObject PickKamenPrefab()
    {
        bool hasKamen1 = HasKamenTemplate(kamen1);
        bool hasKamen2 = HasKamenTemplate(kamen2);

        if (hasKamen1 && hasKamen2)
            return Random.value > 0.5f ? kamen1 : kamen2;

        if (hasKamen1)
            return kamen1;

        return hasKamen2 ? kamen2 : null;
    }

    bool HasKamenPrefab()
    {
        return HasKamenTemplate(kamen1) || HasKamenTemplate(kamen2);
    }

    bool HasKamenTemplate(GameObject source)
    {
        return source != null && source.GetComponentInChildren<Renderer>(true) != null;
    }

    void EnsureKamenPrefabs()
    {
        EnsureKamenMaterials();

        if (!HasKamenTemplate(kamen1))
            kamen1 = FindSceneTemplate("kamen1");

        if (!HasKamenTemplate(kamen2))
            kamen2 = FindSceneTemplate("kamen2");

#if UNITY_EDITOR
        if (!HasKamenTemplate(kamen1))
        {
            GameObject asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/kamen1.fbx");
            if (asset != null)
                kamen1 = asset;
        }

        if (!HasKamenTemplate(kamen2))
        {
            GameObject asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/kamen2.fbx");
            if (asset != null)
                kamen2 = asset;
        }
#endif
    }

    void EnsureKamenMaterials()
    {
        if (kamen1Material != null && kamen2Material != null)
            return;

#if UNITY_EDITOR
        if (kamen1Material == null)
            kamen1Material = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/Materials/stone1.mat");

        if (kamen2Material == null)
            kamen2Material = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/Materials/stone2.mat");
#endif
        if (kamen1Material == null)
            kamen1Material = Resources.Load<Material>("Models/Materials/stone1");

        if (kamen2Material == null)
            kamen2Material = Resources.Load<Material>("Models/Materials/stone2");
    }

    void ApplyKamenMaterial(GameObject obj, GameObject sourcePrefab)
    {
        Material material = GetKamenMaterial(sourcePrefab);
        if (material == null)
            return;

        foreach (Renderer renderer in obj.GetComponentsInChildren<Renderer>(true))
            renderer.sharedMaterial = material;
    }

    Material GetKamenMaterial(GameObject sourcePrefab)
    {
        if (sourcePrefab == null)
            return null;

        if (sourcePrefab == kamen1 || sourcePrefab.name == "kamen1")
            return kamen1Material;

        if (sourcePrefab == kamen2 || sourcePrefab.name == "kamen2")
            return kamen2Material;

        return null;
    }

    static GameObject FindSceneTemplate(string objectName)
    {
        GameObject[] objects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in objects)
        {
            if (obj.name != objectName || !obj.scene.IsValid())
                continue;

            if (obj.transform.parent != null)
                continue;

            return obj;
        }

        foreach (GameObject obj in objects)
        {
            if (obj.name == objectName && obj.scene.IsValid())
                return obj;
        }

        return null;
    }
}
