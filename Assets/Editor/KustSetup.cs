using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class KustSetup
{
    const string KustFbxPath = "Assets/Models/kust.fbx";
    const string KustMaterialPath = "Assets/Models/kusttext.mat";

    static KustSetup()
    {
        EditorApplication.delayCall += TryAutoSetupOnLoad;
    }

    static void TryAutoSetupOnLoad()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (!System.IO.File.Exists(KustFbxPath))
            return;

        ForestRisGenerator generator = Object.FindObjectOfType<ForestRisGenerator>();
        if (generator == null)
            return;

        if (generator.kust != null && generator.kust.scene.IsValid())
            return;

        SetupKustTemplate(false);
    }

    [MenuItem("Chronicles/Setup Kust Template")]
    public static void SetupKustTemplateMenu()
    {
        SetupKustTemplate(true);
    }

    static void SetupKustTemplate(bool logSuccess)
    {
        ForestRisGenerator generator = Object.FindObjectOfType<ForestRisGenerator>();
        if (generator == null)
        {
            Debug.LogError("ForestRisGenerator не найден в сцене.");
            return;
        }

        GameObject kustAsset = AssetDatabase.LoadAssetAtPath<GameObject>(KustFbxPath);
        if (kustAsset == null)
        {
            Debug.LogError("Не найден " + KustFbxPath);
            return;
        }

        Material kustMat = AssetDatabase.LoadAssetAtPath<Material>(KustMaterialPath);
        GameObject existing = GameObject.Find("kust");
        GameObject template;

        if (existing != null)
        {
            template = existing;
        }
        else
        {
            template = (GameObject)PrefabUtility.InstantiatePrefab(kustAsset);
            template.name = "kust";
            template.transform.SetParent(null);
            template.transform.position = new Vector3(0f, -500f, 0f);
        }

        template.transform.localScale = Vector3.one * 9.35f;
        template.layer = LayerMask.NameToLayer("IgnoreNavMesh");

        if (kustMat != null)
        {
            foreach (Renderer renderer in template.GetComponentsInChildren<Renderer>(true))
                renderer.sharedMaterial = kustMat;
        }

        SerializedObject serializedGenerator = new SerializedObject(generator);
        serializedGenerator.FindProperty("kust").objectReferenceValue = template;
        serializedGenerator.FindProperty("kustBaseScale").floatValue = 9.35f;
        if (kustMat != null)
            serializedGenerator.FindProperty("kustMaterial").objectReferenceValue = kustMat;
        serializedGenerator.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        if (logSuccess)
            Debug.Log("Шаблон kust настроен: масштаб 9.35, материал kusttext, ссылка на ForestRisGenerator.");
    }
}
