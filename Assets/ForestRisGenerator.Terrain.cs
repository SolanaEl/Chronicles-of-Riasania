using UnityEngine;
using Unity.AI.Navigation;

public partial class ForestRisGenerator
{
    void BakeNavMesh()
    {
        NavMeshSurface surface = GetComponent<NavMeshSurface>();
        if (surface == null)
            surface = gameObject.AddComponent<NavMeshSurface>();

        int excludedLayers = 0;
        if (ignoreNavMeshLayer >= 0)
            excludedLayers |= 1 << ignoreNavMeshLayer;
        if (smallObjectsLayer >= 0)
            excludedLayers |= 1 << smallObjectsLayer;
        if (largeObjectsLayer >= 0)
            excludedLayers |= 1 << largeObjectsLayer;

        surface.layerMask = excludedLayers != 0 ? ~excludedLayers : ~0;
        surface.collectObjects = CollectObjects.Children;
        surface.ignoreNavMeshAgent = true;
        surface.ignoreNavMeshObstacle = true;
        surface.RemoveData();
        surface.BuildNavMesh();
    }

    void Divide(int x, int y, int w, int h, float c1, float c2, float c3, float c4)
    {
        if (w <= 1 && h <= 1)
        {
            heightMap[x, y] = Mathf.Clamp01((c1 + c2 + c3 + c4) * 0.25f);
            return;
        }

        int midX = x + w / 2;
        int midY = y + h / 2;

        float middle = Mathf.Clamp01((c1 + c2 + c3 + c4) * 0.25f + Displace(w + h));

        float edge1 = (c1 + c2) * 0.5f;
        float edge2 = (c2 + c3) * 0.5f;
        float edge3 = (c3 + c4) * 0.5f;
        float edge4 = (c4 + c1) * 0.5f;

        Divide(x, y, w / 2, h / 2, c1, edge1, middle, edge4);
        Divide(midX, y, w / 2, h / 2, edge1, c2, edge2, middle);
        Divide(midX, midY, w / 2, h / 2, middle, edge2, c3, edge3);
        Divide(x, midY, w / 2, h / 2, edge4, middle, edge3, c4);
    }

    float Displace(float num)
    {
        float max = num / (terrainSize * 2f) * grain * R;
        return (Random.value - 0.5f) * max;
    }

    void ApplyToTerrain()
    {
        if (terrain.terrainData == null) return;
        terrain.terrainData.heightmapResolution = terrainSize;
        terrain.terrainData.size = new Vector3(terrainSize, terrainHeight, terrainSize);
        terrain.terrainData.SetHeights(0, 0, heightMap);
    }

    void ApplyTexturing()
    {
        TerrainData data = terrain.terrainData;
        data.terrainLayers = new TerrainLayer[] { earth, grass, foliage };

        int alphamapWidth = data.alphamapWidth;
        int alphamapHeight = data.alphamapHeight;
        float[,,] alphaMap = new float[alphamapWidth, alphamapHeight, 3];

        for (int y = 0; y < alphamapHeight; y++)
        {
            for (int x = 0; x < alphamapWidth; x++)
            {
                int mapX = Mathf.FloorToInt((float)x / alphamapWidth * (terrainSize - 1));
                int mapY = Mathf.FloorToInt((float)y / alphamapHeight * (terrainSize - 1));
                float h = heightMap[mapX, mapY];

                int layerIndex = 0;

                if (h < 0.3f) layerIndex = 0;
                else if (h < 0.7f) layerIndex = 1;
                else layerIndex = 2;

                alphaMap[x, y, layerIndex] = 1f;
            }
        }
        data.SetAlphamaps(0, 0, alphaMap);
    }
}
