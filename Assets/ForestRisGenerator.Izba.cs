using UnityEngine;

public partial class ForestRisGenerator
{
    void SpawnIzba(Vector3 terrainPosition, float terrainWidth, float terrainLength)
    {
        if (izba == null)
            return;

        int spawned = 0;
        int maxAttempts = maxIzbaCount * 30;

        for (int attempt = 0; attempt < maxAttempts && spawned < maxIzbaCount; attempt++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(0f, izbaCenterRadius);
            float normalizedX = 0.5f + Mathf.Cos(angle) * radius;
            float normalizedZ = 0.5f + Mathf.Sin(angle) * radius;

            Vector3 pos = GetWorldPosition(terrainPosition, terrainWidth, terrainLength, normalizedX, normalizedZ);
            if (IsTooCloseToOtherIzba(pos))
                continue;

            float randomDepth = Random.Range(-0.05f, 0.25f);
            pos.y += randomDepth;

            float randomRotationY = Random.Range(0f, 360f);
            float randomTiltX = Random.Range(-4f, 4f);
            float randomTiltZ = Random.Range(-4f, 4f);
            Quaternion rotation = Quaternion.Euler(randomTiltX, randomRotationY, randomTiltZ);

            GameObject obj = Instantiate(izba, pos, rotation);
            obj.transform.SetParent(transform);
            obj.transform.localScale = Vector3.one * izbaScale;
            ApplyIzbaMaterial(obj);
            SetLayerRecursively(obj, ignoreNavMeshLayer);
            EnsureIzbaBlockers(obj);
            obj.SetActive(true);

            izbaSpawns.Add(GetIzbaSpawnInfo(obj, pos));
            TrySpawnKustNear(pos, terrainPosition, terrainWidth, terrainLength);
            spawned++;
        }
    }

    IzbaSpawnInfo GetIzbaSpawnInfo(GameObject obj, Vector3 fallbackCenter)
    {
        Bounds bounds = new Bounds(obj.transform.position, Vector3.zero);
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

        if (!hasBounds)
        {
            return new IzbaSpawnInfo
            {
                center = fallbackCenter,
                clearRadius = izbaScale * 0.75f + treeIzbaMargin
            };
        }

        Vector3 center = bounds.center;
        center.y = fallbackCenter.y;

        return new IzbaSpawnInfo
        {
            center = center,
            clearRadius = Mathf.Max(bounds.extents.x, bounds.extents.z) + treeIzbaMargin
        };
    }

    void ApplyIzbaMaterial(GameObject obj)
    {
        if (izbaMaterial == null)
            return;

        foreach (Renderer renderer in obj.GetComponentsInChildren<Renderer>(true))
            renderer.sharedMaterial = izbaMaterial;
    }

    void EnsureIzbaBlockers(GameObject obj)
    {
        if (!TryGetRendererBounds(obj, out Bounds bounds))
            return;

        Vector3 colliderSize = GetIzbaColliderSize(bounds);
        Vector3 center = bounds.center;

        GameObject physics = new GameObject("IzbaPhysics");
        physics.layer = 0;
        physics.transform.SetParent(transform, true);
        physics.transform.position = center;
        physics.transform.rotation = Quaternion.identity;
        physics.transform.localScale = Vector3.one;

        BoxCollider box = physics.AddComponent<BoxCollider>();
        box.center = Vector3.zero;
        box.size = colliderSize;
        box.isTrigger = false;

        Bounds navBounds = new Bounds(center, colliderSize);
        AddNavMeshCarveObstacle(navBounds, izbaNavPadding);
    }

    Vector3 GetIzbaColliderSize(Bounds bounds)
    {
        Vector3 colliderSize = bounds.size;
        colliderSize.x *= izbaColliderScale;
        colliderSize.z *= izbaColliderScale;
        colliderSize.y *= Mathf.Clamp(izbaColliderScale + 0.12f, 0.5f, 0.9f);
        return colliderSize;
    }

    bool IsInsideIzbaClearZone(Vector3 position)
    {
        foreach (IzbaSpawnInfo spawn in izbaSpawns)
        {
            Vector3 flatDelta = position - spawn.center;
            flatDelta.y = 0f;

            if (flatDelta.magnitude < spawn.clearRadius)
                return true;
        }

        return false;
    }

    bool IsTooCloseToOtherIzba(Vector3 position)
    {
        float minDistanceSqr = minIzbaDistance * minIzbaDistance;

        foreach (IzbaSpawnInfo spawn in izbaSpawns)
        {
            Vector3 flatDelta = position - spawn.center;
            flatDelta.y = 0f;

            if (flatDelta.sqrMagnitude < minDistanceSqr)
                return true;
        }

        return false;
    }
}
