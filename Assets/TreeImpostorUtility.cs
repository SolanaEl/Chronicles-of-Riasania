using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class TreeImpostorUtility
{
    static Mesh sharedQuadMesh;

    public static bool SetupImpostorLod(
        GameObject tree,
        float nearScreenHeight,
        float farScreenHeight,
        int layer,
        bool castShadowsOnNearLod)
    {
        if (tree == null || tree.GetComponent<LODGroup>() != null)
            return false;

        Renderer[] meshRenderers = GetMeshRenderers(tree);
        if (meshRenderers.Length == 0)
            return false;

        if (!TryGetBounds(meshRenderers, out Bounds bounds))
            return false;

        Material material = meshRenderers[0].sharedMaterial;
        if (material == null)
            return false;

        GameObject impostorRoot = new GameObject("Impostor");
        impostorRoot.transform.SetParent(tree.transform, false);
        impostorRoot.layer = layer;

        Renderer[] impostorRenderers = CreateCrossBillboards(
            impostorRoot.transform,
            tree.transform,
            bounds,
            material,
            layer);

        foreach (Renderer renderer in meshRenderers)
        {
            renderer.shadowCastingMode = castShadowsOnNearLod ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        foreach (Renderer renderer in impostorRenderers)
        {
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        LODGroup group = tree.AddComponent<LODGroup>();
        group.SetLODs(new[]
        {
            new LOD(nearScreenHeight, meshRenderers),
            new LOD(farScreenHeight, impostorRenderers),
        });
        group.RecalculateBounds();
        return true;
    }

    static Renderer[] GetMeshRenderers(GameObject tree)
    {
        Renderer[] allRenderers = tree.GetComponentsInChildren<Renderer>(true);
        List<Renderer> meshRenderers = new List<Renderer>(allRenderers.Length);

        foreach (Renderer renderer in allRenderers)
        {
            if (IsUnderTransformNamed(renderer.transform, "Impostor"))
                continue;

            meshRenderers.Add(renderer);
        }

        return meshRenderers.ToArray();
    }

    static bool IsUnderTransformNamed(Transform transform, string name)
    {
        Transform current = transform;
        while (current != null)
        {
            if (current.name == name)
                return true;

            current = current.parent;
        }

        return false;
    }

    static bool TryGetBounds(Renderer[] renderers, out Bounds bounds)
    {
        bounds = new Bounds(renderers[0].bounds.center, Vector3.zero);
        bool hasBounds = false;

        foreach (Renderer renderer in renderers)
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

    static Renderer[] CreateCrossBillboards(
        Transform impostorRoot,
        Transform treeRoot,
        Bounds bounds,
        Material material,
        int layer)
    {
        float width = Mathf.Max(bounds.size.x, bounds.size.z) * 0.9f;
        float height = bounds.size.y * 0.98f;
        Vector3 groundWorld = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        Vector3 localCenter = treeRoot.InverseTransformPoint(groundWorld) + Vector3.up * (height * 0.5f);
        impostorRoot.localPosition = localCenter;

        Mesh quadMesh = GetSharedQuadMesh();
        Renderer[] renderers = new Renderer[2];

        for (int i = 0; i < renderers.Length; i++)
        {
            GameObject quadObject = new GameObject(i == 0 ? "BillboardA" : "BillboardB");
            quadObject.transform.SetParent(impostorRoot, false);
            quadObject.layer = layer;
            quadObject.transform.localRotation = Quaternion.Euler(0f, i * 90f, 0f);
            quadObject.transform.localScale = new Vector3(width, height, 1f);

            MeshFilter filter = quadObject.AddComponent<MeshFilter>();
            filter.sharedMesh = quadMesh;

            MeshRenderer renderer = quadObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderers[i] = renderer;
        }

        return renderers;
    }

    static Mesh GetSharedQuadMesh()
    {
        if (sharedQuadMesh != null)
            return sharedQuadMesh;

        sharedQuadMesh = new Mesh { name = "TreeImpostorQuad" };
        sharedQuadMesh.vertices = new[]
        {
            new Vector3(-0.5f, 0f, 0f),
            new Vector3(0.5f, 0f, 0f),
            new Vector3(0.5f, 1f, 0f),
            new Vector3(-0.5f, 1f, 0f),
        };
        sharedQuadMesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
        sharedQuadMesh.uv = new[]
        {
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(1f, 1f),
            new Vector2(0f, 1f),
        };
        sharedQuadMesh.RecalculateNormals();
        sharedQuadMesh.UploadMeshData(true);
        return sharedQuadMesh;
    }
}
