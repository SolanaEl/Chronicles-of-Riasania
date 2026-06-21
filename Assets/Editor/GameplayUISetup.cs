using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static partial class GameplayUISetup
{
    const string PranikPrefabPath = "Assets/Prefabs/PranikPickup.prefab";
    const string SkillPanelSpritePath = "Assets/MenuUI/gamemenuset/skillpanel.png";
    const string PointPanelSpritePath = "Assets/MenuUI/gamemenuset/pointpanel.png";

    [MenuItem("Chronicles/Setup Gameplay In Hierarchy")]
    public static void SetupGameplayInHierarchy()
    {
        PranikPickup prefab = CreateOrUpdatePranikPrefab();
        SetupSceneHierarchy(prefab);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Gameplay UI и префаб PranikPickup готовы. Сохраните сцену (Ctrl+S).");
    }

    [MenuItem("Chronicles/Update Pranik Pickup Prefab")]
    public static void UpdatePranikPrefabMenu()
    {
        CreateOrUpdatePranikPrefab();
        AssetDatabase.SaveAssets();
        Debug.Log("Префаб PranikPickup обновлён.");
    }

    static PranikPickup CreateOrUpdatePranikPrefab()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        Sprite pranikSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/MenuUI/pranik.png");
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PranikPrefabPath);

        GameObject root;
        if (existing != null)
        {
            root = PrefabUtility.LoadPrefabContents(PranikPrefabPath);
        }
        else
        {
            root = new GameObject("PranikPickup");
        }

        PranikPickup pickup = root.GetComponent<PranikPickup>();
        if (pickup == null)
            pickup = root.AddComponent<PranikPickup>();

        Transform visual = root.transform.Find("Visual");
        if (visual == null)
        {
            GameObject visualObj = new GameObject("Visual");
            visualObj.transform.SetParent(root.transform, false);
            visual = visualObj.transform;
        }

        SpriteRenderer renderer = visual.GetComponent<SpriteRenderer>();
        if (renderer == null)
            renderer = visual.gameObject.AddComponent<SpriteRenderer>();

        renderer.sprite = pranikSprite;
        renderer.sortingOrder = 50;

        Transform prompt = visual.Find("PromptE");
        if (prompt == null)
        {
            GameObject promptObj = new GameObject("PromptE");
            promptObj.transform.SetParent(visual, false);
            prompt = promptObj.transform;
        }

        TextMeshPro promptText = prompt.GetComponent<TextMeshPro>();
        if (promptText == null)
            promptText = prompt.gameObject.AddComponent<TextMeshPro>();

        if (TMP_Settings.defaultFontAsset != null)
            promptText.font = TMP_Settings.defaultFontAsset;

        promptText.text = "E";
        promptText.fontSize = 22f;
        promptText.fontStyle = FontStyles.Bold;
        promptText.alignment = TextAlignmentOptions.Center;
        promptText.color = new Color(1f, 0.95f, 0.2f);
        promptText.enableWordWrapping = false;
        prompt.gameObject.SetActive(false);

        SerializedObject so = new SerializedObject(pickup);
        so.FindProperty("visualRoot").objectReferenceValue = visual;
        so.FindProperty("spriteRenderer").objectReferenceValue = renderer;
        so.FindProperty("promptText").objectReferenceValue = promptText;
        so.FindProperty("visualScale").floatValue = 0.7f;
        so.FindProperty("promptHeightFactor").floatValue = 1.25f;
        so.FindProperty("promptFontSize").floatValue = 22f;
        so.FindProperty("pickupRadius").floatValue = 8f;
        so.ApplyModifiedPropertiesWithoutUndo();

        pickup.ApplyVisualSettings();

        PranikPickup saved;
        if (existing != null)
        {
            PrefabUtility.SaveAsPrefabAsset(root, PranikPrefabPath);
            PrefabUtility.UnloadPrefabContents(root);
            saved = AssetDatabase.LoadAssetAtPath<PranikPickup>(PranikPrefabPath);
        }
        else
        {
            saved = PrefabUtility.SaveAsPrefabAsset(root, PranikPrefabPath).GetComponent<PranikPickup>();
            Object.DestroyImmediate(root);
        }

        return saved;
    }
}
