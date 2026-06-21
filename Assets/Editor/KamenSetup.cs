using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class KamenSetup
{
    const string Kamen1MaterialPath = "Assets/Models/Materials/stone1.mat";
    const string Kamen2MaterialPath = "Assets/Models/Materials/stone2.mat";

    static KamenSetup()
    {
        EditorApplication.delayCall += TryAutoWire;
    }

    static void TryAutoWire()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        ForestRisGenerator generator = Object.FindObjectOfType<ForestRisGenerator>();
        if (generator == null)
            return;

        if (HasTemplate(generator.kamen1) && HasTemplate(generator.kamen2))
            return;

        WireKamenTemplates(false);
    }

    [MenuItem("Chronicles/Setup Kamen Templates")]
    public static void WireKamenTemplatesMenu()
    {
        WireKamenTemplates(true);
    }

    static void WireKamenTemplates(bool logSuccess)
    {
        ForestRisGenerator generator = Object.FindObjectOfType<ForestRisGenerator>();
        if (generator == null)
        {
            Debug.LogError("ForestRisGenerator не найден в сцене.");
            return;
        }

        GameObject kamen1Template = FindRootTemplate("kamen1");
        GameObject kamen2Template = FindRootTemplate("kamen2");

        if (kamen1Template == null || kamen2Template == null)
        {
            Debug.LogError("В сцене нужны корневые объекты kamen1 и kamen2.");
            return;
        }

        Material stone1 = AssetDatabase.LoadAssetAtPath<Material>(Kamen1MaterialPath);
        Material stone2 = AssetDatabase.LoadAssetAtPath<Material>(Kamen2MaterialPath);
        int ignoreLayer = LayerMask.NameToLayer("IgnoreNavMesh");

        SetupTemplate(kamen1Template, stone1, ignoreLayer);
        SetupTemplate(kamen2Template, stone2, ignoreLayer);

        SerializedObject serializedGenerator = new SerializedObject(generator);
        serializedGenerator.FindProperty("kamen1").objectReferenceValue = kamen1Template;
        serializedGenerator.FindProperty("kamen2").objectReferenceValue = kamen2Template;
        if (stone1 != null)
            serializedGenerator.FindProperty("kamen1Material").objectReferenceValue = stone1;
        if (stone2 != null)
            serializedGenerator.FindProperty("kamen2Material").objectReferenceValue = stone2;
        serializedGenerator.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        if (logSuccess)
            Debug.Log("Шаблоны kamen1/kamen2 подключены к ForestRisGenerator.");
    }

    static void SetupTemplate(GameObject template, Material material, int ignoreLayer)
    {
        if (ignoreLayer >= 0)
            template.layer = ignoreLayer;

        if (material == null)
            return;

        foreach (Renderer renderer in template.GetComponentsInChildren<Renderer>(true))
            renderer.sharedMaterial = material;
    }

    static GameObject FindRootTemplate(string objectName)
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

        return null;
    }

    static bool HasTemplate(GameObject obj)
    {
        return obj != null && obj.GetComponentInChildren<Renderer>(true) != null;
    }
}
