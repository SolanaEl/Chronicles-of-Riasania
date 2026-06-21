using UnityEngine;

public partial class ForestRisGenerator
{
    void SpawnVegetation()
    {
        foreach (Transform child in transform)
        {
            if (Application.isPlaying) Destroy(child.gameObject);
            else DestroyImmediate(child.gameObject);
        }

        Vector3 terrainPosition = terrain.transform.position;
        float terrainWidth = terrain.terrainData.size.x;
        float terrainLength = terrain.terrainData.size.z;

        izbaSpawns.Clear();
        treeSpawnPositions.Clear();

        SpawnIzba(terrainPosition, terrainWidth, terrainLength);
        SpawnTrees(terrainPosition, terrainWidth, terrainLength);
        SpawnKust(terrainPosition, terrainWidth, terrainLength);
        SpawnKamen(terrainPosition, terrainWidth, terrainLength);
    }

    void SpawnTrava(Vector3 terrainPosition, float terrainWidth, float terrainLength)
    {
        if (trava == null)
            return;

        const float jitter = 2f;
        int step = Mathf.Max(4, travaSpawnStep);

        for (int x = 0; x < terrainSize; x += step)
        {
            for (int z = 0; z < terrainSize; z += step)
            {
                if (Random.value * 100f >= spawnChance)
                    continue;

                float normalizedX = (float)x / (terrainSize - 1);
                float normalizedZ = (float)z / (terrainSize - 1);
                Vector3 pos = GetWorldPosition(terrainPosition, terrainWidth, terrainLength, normalizedX, normalizedZ);

                pos.x += Random.Range(-jitter, jitter);
                pos.z += Random.Range(-jitter, jitter);
                pos.y = terrain.SampleHeight(pos);

                SpawnPrefab(trava, pos, false, true);
            }
        }
    }

    void SpawnTrees(Vector3 terrainPosition, float terrainWidth, float terrainLength)
    {
        if (bereza1 == null && bereza2 == null)
            return;

        int step = Mathf.Max(6, treeSampleStep);
        int samples = (terrainSize / step) * (terrainSize / step);

        for (int i = 0; i < samples; i++)
        {
            if (Random.value * 100f >= spawnChance)
                continue;

            int x = Random.Range(0, terrainSize);
            int z = Random.Range(0, terrainSize);

            float normalizedX = (float)x / (terrainSize - 1);
            float normalizedZ = (float)z / (terrainSize - 1);

            Vector3 treePos = GetWorldPosition(terrainPosition, terrainWidth, terrainLength, normalizedX, normalizedZ);
            if (IsInsideIzbaClearZone(treePos))
                continue;

            float h = heightMap[x, z];
            if (h < 0.25f || h >= 0.8f)
                continue;

            GameObject prefab = bereza1 != null && bereza2 != null
                ? (Random.value > 0.5f ? bereza1 : bereza2)
                : (bereza1 != null ? bereza1 : bereza2);

            SpawnPrefab(prefab, treePos, true);
            treeSpawnPositions.Add(treePos);
            TrySpawnKustNear(treePos, terrainPosition, terrainWidth, terrainLength);
        }
    }

    void SpawnKust(Vector3 terrainPosition, float terrainWidth, float terrainLength)
    {
        if (!HasKustPrefab())
            return;

        int step = Mathf.Max(5, kustSampleStep);
        int samples = (terrainSize / step) * (terrainSize / step);

        for (int i = 0; i < samples; i++)
        {
            int x = Random.Range(0, terrainSize);
            int z = Random.Range(0, terrainSize);

            float normalizedX = (float)x / (terrainSize - 1);
            float normalizedZ = (float)z / (terrainSize - 1);
            Vector3 pos = GetWorldPosition(terrainPosition, terrainWidth, terrainLength, normalizedX, normalizedZ);

            pos.x += Random.Range(-2f, 2f);
            pos.z += Random.Range(-2f, 2f);

            if (IsInsideIzbaClearZone(pos))
                continue;

            float h = heightMap[x, z];
            if (h < 0.32f || h >= 0.88f)
                continue;

            float chance = kustSpawnChance;
            float nearestDistance = GetNearestVegetationDistance(pos);

            if (nearestDistance <= kustNearObjectDistance)
                chance *= kustNearObjectChanceMultiplier;
            else if (nearestDistance <= kustMediumDistance)
                chance *= 1.25f;

            if (Random.value * 100f >= chance)
                continue;

            pos.y = terrain.SampleHeight(pos);
            SpawnKustPrefab(pos);
        }
    }

    float GetNearestVegetationDistance(Vector3 position)
    {
        float best = float.MaxValue;

        foreach (Vector3 treePos in treeSpawnPositions)
        {
            Vector3 delta = position - treePos;
            delta.y = 0f;
            best = Mathf.Min(best, delta.magnitude);
        }

        foreach (IzbaSpawnInfo spawn in izbaSpawns)
        {
            Vector3 delta = position - spawn.center;
            delta.y = 0f;
            best = Mathf.Min(best, delta.magnitude);
        }

        return best;
    }

    void TrySpawnKustNear(Vector3 center, Vector3 terrainPosition, float terrainWidth, float terrainLength)
    {
        if (!HasKustPrefab())
            return;

        int bushCount = Random.Range(1, 4);
        for (int i = 0; i < bushCount; i++)
        {
            if (Random.value > 0.55f)
                continue;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Random.Range(2.5f, 9f);
            Vector3 pos = center + new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);

            if (IsInsideIzbaClearZone(pos))
                continue;

            pos.y = terrain.SampleHeight(pos);
            SpawnKustPrefab(pos);
        }
    }
}
