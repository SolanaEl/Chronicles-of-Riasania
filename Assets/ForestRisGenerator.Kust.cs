using UnityEngine;

public partial class ForestRisGenerator
{
    void SpawnKustPrefab(Vector3 pos)
    {
        float sink = Random.Range(0.06f, kustTerrainSink);
        pos.y -= sink;

        float randomRotationY = Random.Range(0f, 360f);
        float randomTiltX = Random.Range(-8f, 8f);
        float randomTiltZ = Random.Range(-8f, 8f);
        Quaternion rotation = Quaternion.Euler(randomTiltX, randomRotationY, randomTiltZ);

        GameObject obj = Instantiate(kust, pos, rotation);
        obj.SetActive(true);
        obj.transform.SetParent(transform);

        float templateScale = GetKustTemplateScale();
        float size = templateScale * Random.Range(kustScaleMin, kustScaleMax);
        obj.transform.localScale = new Vector3(
            size * Random.Range(0.93f, 1.07f),
            size * Random.Range(0.86f, 1.14f),
            size * Random.Range(0.93f, 1.07f));

        ApplyKustMaterial(obj);
        ApplySmallObjectSpawnSettings(obj);
    }

    float GetKustTemplateScale()
    {
        if (kust != null && kust.scene.IsValid())
            return kust.transform.localScale.x;

        return kustBaseScale;
    }

    bool HasKustPrefab()
    {
        return IsUsableSpawnSource(kust);
    }

    bool IsUsableKustSource(GameObject source)
    {
        return IsUsableSpawnSource(source);
    }

    void EnsureKustPrefab()
    {
        EnsureKustMaterial();

        if (HasKustPrefab())
            return;

        GameObject sceneKust = GameObject.Find("kust");
        if (sceneKust != null)
        {
            kust = sceneKust;
            return;
        }

#if UNITY_EDITOR
        GameObject asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/kust.fbx");
        if (asset != null)
            kust = asset;
#endif
    }

    void EnsureKustMaterial()
    {
        if (kustMaterial != null)
            return;

#if UNITY_EDITOR
        kustMaterial = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/kusttext.mat");
#endif
    }

    void ApplyKustMaterial(GameObject obj)
    {
        if (kustMaterial == null)
            return;

        foreach (Renderer renderer in obj.GetComponentsInChildren<Renderer>(true))
            renderer.sharedMaterial = kustMaterial;
    }

    bool IsUsableSpawnSource(GameObject source)
    {
        if (source == null)
            return false;

        if (source.scene.IsValid())
            return true;

        return source.GetComponentInChildren<MeshFilter>(true) != null
            || source.GetComponentInChildren<Renderer>(true) != null;
    }
}
