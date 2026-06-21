using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BerezaLODSetup
{
    const string Bereza1FbxPath = "Assets/Models/bereza1.fbx";
    const string Bereza2FbxPath = "Assets/Models/bereza2.fbx";

    [InitializeOnLoadMethod]
    static void AutoSetupOnLoad()
    {
        EditorApplication.delayCall += TryAutoSetupOnLoad;
    }

    static void TryAutoSetupOnLoad()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (!System.IO.File.Exists(Bereza1FbxPath) || !System.IO.File.Exists(Bereza2FbxPath))
            return;

        ForestRisGenerator generator = Object.FindObjectOfType<ForestRisGenerator>();
        if (generator == null)
            return;

        bool changed = false;
        changed |= EnsureSceneTreeImpostor("bereza1", generator);
        changed |= EnsureSceneTreeImpostor("bereza2", generator);

        if (changed)
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    [MenuItem("Chronicles/Setup Bereza LOD")]
    public static void SetupBerezaLodMenu()
    {
        ForestRisGenerator generator = Object.FindObjectOfType<ForestRisGenerator>();
        bool changed = EnsureSceneTreeImpostor("bereza1", generator);
        changed |= EnsureSceneTreeImpostor("bereza2", generator);

        if (changed)
        {
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Impostor LOD добавлен на шаблоны bereza1/bereza2.");
        }
        else
        {
            Debug.Log("Impostor LOD уже настроен на bereza1/bereza2.");
        }
    }

    static bool EnsureSceneTreeImpostor(string objectName, ForestRisGenerator generator)
    {
        GameObject tree = GameObject.Find(objectName);
        if (tree == null)
            return false;

        if (tree.GetComponent<LODGroup>() != null)
            return false;

        float nearHeight = generator != null ? generator.treeNearLodHeight : 0.32f;
        float farHeight = generator != null ? generator.treeFarLodHeight : 0.06f;
        int layer = tree.layer;

        return TreeImpostorUtility.SetupImpostorLod(tree, nearHeight, farHeight, layer, false);
    }
}
