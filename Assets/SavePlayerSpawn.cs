using UnityEngine;
using UnityEngine.AI;

public class SavePlayerSpawn : MonoBehaviour
{
    public static SavePlayerSpawn Instance { get; private set; }

    [SerializeField] Terrain terrain;
    [SerializeField] float spawnObstacleRadius = 3f;
    [SerializeField] float spawnOffsetRadius = 8f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public static SavePlayerSpawn EnsureExists()
    {
        if (Instance != null)
            return Instance;

        SavePlayerSpawn existing = Object.FindObjectOfType<SavePlayerSpawn>();
        if (existing != null)
            return existing;

        GameObject spawnObject = new GameObject("SavePlayerSpawn");
        return spawnObject.AddComponent<SavePlayerSpawn>();
    }

    public void WarpPlayerFromSave(PlayerController player, GameSaveData data)
    {
        if (player == null || data == null)
            return;

        if (terrain == null)
            terrain = Object.FindObjectOfType<Terrain>();

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;

        Vector3 position = ResolvePosition(data.posX, data.posZ, player);
        float pitch = Mathf.Clamp(data.cameraPitch, -90f, 90f);

        player.transform.position = position;
        player.transform.localRotation = Quaternion.Euler(pitch, data.rotY, 0f);

        Physics.SyncTransforms();

        if (controller != null)
            controller.enabled = true;
    }

    public void WarpPlayerToMapCenter(PlayerController player)
    {
        if (player == null)
            return;

        if (terrain == null)
            terrain = Object.FindObjectOfType<Terrain>();

        if (terrain == null)
            return;

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;

        Vector3 terrainPos = terrain.transform.position;
        Vector3 terrainSize = terrain.terrainData.size;
        float centerX = terrainPos.x + terrainSize.x * 0.5f;
        float centerZ = terrainPos.z + terrainSize.z * 0.5f;

        Vector3 position = FindClearSpawnPosition(centerX, centerZ, player);
        player.transform.position = position;

        Physics.SyncTransforms();

        if (controller != null)
            controller.enabled = true;
    }

    Vector3 FindClearSpawnPosition(float centerX, float centerZ, PlayerController player)
    {
        Vector3 center = ResolvePosition(centerX, centerZ, player);
        if (!IsSpawnBlocked(center, player))
            return center;

        const int directionCount = 8;
        for (int i = 0; i < directionCount; i++)
        {
            float angle = i * (Mathf.PI * 2f / directionCount);
            float offsetX = centerX + Mathf.Cos(angle) * spawnOffsetRadius;
            float offsetZ = centerZ + Mathf.Sin(angle) * spawnOffsetRadius;
            Vector3 candidate = ResolvePosition(offsetX, offsetZ, player);

            if (!IsSpawnBlocked(candidate, player))
                return candidate;
        }

        return center;
    }

    bool IsSpawnBlocked(Vector3 position, PlayerController player)
    {
        Vector3 checkCenter = position + Vector3.up * 1.5f;
        Collider[] hits = Physics.OverlapSphere(
            checkCenter,
            spawnObstacleRadius,
            ~0,
            QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            if (hit == null)
                continue;

            if (player != null && hit.transform.IsChildOf(player.transform))
                continue;

            if (hit is TerrainCollider)
                continue;

            return true;
        }

        return false;
    }

    Vector3 ResolvePosition(float x, float z, PlayerController player)
    {
        float margin = player != null ? player.MapEdgeMargin : 105f;
        CharacterController controller = player != null ? player.GetComponent<CharacterController>() : null;
        float heightOffset = controller != null
            ? controller.height * 0.5f + controller.skinWidth + 0.1f
            : 2f;

        float clampedX = x;
        float clampedZ = z;

        if (terrain != null)
        {
            Vector3 terrainPos = terrain.transform.position;
            Vector3 terrainSize = terrain.terrainData.size;

            clampedX = Mathf.Clamp(
                x,
                terrainPos.x + margin,
                terrainPos.x + terrainSize.x - margin);
            clampedZ = Mathf.Clamp(
                z,
                terrainPos.z + margin,
                terrainPos.z + terrainSize.z - margin);
        }

        Vector3 samplePoint = new Vector3(clampedX, 0f, clampedZ);
        if (terrain != null)
            samplePoint.y = terrain.SampleHeight(samplePoint) + 2f;

        if (NavMesh.SamplePosition(samplePoint, out NavMeshHit navHit, 25f, NavMesh.AllAreas))
        {
            clampedX = navHit.position.x;
            clampedZ = navHit.position.z;
        }

        float groundY = terrain != null
            ? terrain.SampleHeight(new Vector3(clampedX, 0f, clampedZ))
            : 0f;

        return new Vector3(clampedX, groundY + heightOffset, clampedZ);
    }
}
