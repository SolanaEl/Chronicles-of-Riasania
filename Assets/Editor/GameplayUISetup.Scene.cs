using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static partial class GameplayUISetup
{
    static void SetupSceneHierarchy(PranikPickup prefab)
    {
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Canvas не найден в сцене.");
            return;
        }

        GameObject volna = GameObject.Find("Volna");
        if (volna != null)
            volna.SetActive(false);

        Transform hudRoot = canvas.transform.Find("GameplayHUD");
        if (hudRoot == null)
        {
            GameObject hudObj = new GameObject("GameplayHUD", typeof(RectTransform));
            hudObj.transform.SetParent(canvas.transform, false);
            hudObj.layer = canvas.gameObject.layer;
            hudRoot = hudObj.transform;

            RectTransform hudRect = hudObj.GetComponent<RectTransform>();
            StretchFullScreen(hudRect);
        }

        TMP_Text waveText = FindOrCreateHudText(hudRoot, "WaveCounterText", "1", new Vector2(-45f, -30f));
        TMP_Text killsText = FindOrCreateHudText(hudRoot, "KillCounterText", "0", new Vector2(-45f, -105f));
        TMP_Text pranikText = FindOrCreateHudText(hudRoot, "PranikCounterText", "0", new Vector2(-45f, -175f));

        SetupPointPanel(hudRoot);
        SetupCounterTexts(hudRoot);
        SetupSkillPanel(canvas.transform);
        EnsureFrontHpHierarchy();

        GameHUD gameHud = Object.FindObjectOfType<GameHUD>();
        if (gameHud == null)
        {
            GameObject hudSystems = GameObject.Find("GameSystems");
            if (hudSystems == null)
                hudSystems = new GameObject("GameSystems");

            gameHud = hudSystems.GetComponent<GameHUD>();
            if (gameHud == null)
                gameHud = hudSystems.AddComponent<GameHUD>();
        }

        SerializedObject hudSo = new SerializedObject(gameHud);
        hudSo.FindProperty("waveText").objectReferenceValue = waveText;
        hudSo.FindProperty("killsText").objectReferenceValue = killsText;
        hudSo.FindProperty("pranikText").objectReferenceValue = pranikText;
        hudSo.ApplyModifiedPropertiesWithoutUndo();

        KillCounter killCounter = Object.FindObjectOfType<KillCounter>();
        if (killCounter == null)
        {
            GameObject killCounterObj = new GameObject("KillCounter");
            killCounterObj.transform.SetParent(GameObject.Find("GameSystems")?.transform);
            killCounter = killCounterObj.AddComponent<KillCounter>();
        }

        PranikManager pranikManager = Object.FindObjectOfType<PranikManager>();
        if (pranikManager == null)
        {
            GameObject systems = GameObject.Find("GameSystems") ?? new GameObject("GameSystems");
            pranikManager = systems.GetComponent<PranikManager>();
            if (pranikManager == null)
                pranikManager = systems.AddComponent<PranikManager>();
        }

        SerializedObject pranikSo = new SerializedObject(pranikManager);
        pranikSo.FindProperty("pickupPrefab").objectReferenceValue = prefab;
        pranikSo.FindProperty("pranikSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/MenuUI/pranik.png");
        pranikSo.FindProperty("pickupScale").floatValue = 0.7f;
        pranikSo.ApplyModifiedPropertiesWithoutUndo();

        SetupHealSkillUi(canvas.transform);
        WireEnemySpawner();
        SetupPauseAndContinue(canvas);
    }

    [MenuItem("Chronicles/Setup Pause Menu In Hierarchy")]
    public static void SetupPauseMenuInHierarchy()
    {
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Canvas не найден в сцене.");
            return;
        }

        Transform existing = canvas.transform.Find("PauseUI");
        if (existing != null)
            Object.DestroyImmediate(existing.gameObject);

        MainMenuUIBuilder.BuildGameplayPauseUI(canvas.GetComponent<RectTransform>());
        GameplayPauseBlurSetup.EnsurePauseBlurLayer(canvas.transform);

        GameObject systems = GameObject.Find("GameSystems") ?? new GameObject("GameSystems");
        if (systems.GetComponent<PauseMenuController>() == null)
            systems.AddComponent<PauseMenuController>();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Pause UI и PauseBlurLayer готовы. Сохраните сцену (Ctrl+S).");
    }

    static void SetupPauseAndContinue(Canvas canvas)
    {
        GameObject systems = GameObject.Find("GameSystems") ?? new GameObject("GameSystems");

        if (systems.GetComponent<PauseMenuController>() == null)
            systems.AddComponent<PauseMenuController>();

        if (canvas.transform.Find("PauseUI") == null)
            MainMenuUIBuilder.BuildGameplayPauseUI(canvas.GetComponent<RectTransform>());

        GameplayPauseBlurSetup.EnsurePauseBlurLayer(canvas.transform);
        WaveUpgradeUISetup.SetupInHierarchySilent(canvas);
    }

    static void WireEnemySpawner()
    {
        EnemySpawner spawner = Object.FindObjectOfType<EnemySpawner>();
        if (spawner == null)
            return;

        GameHUD hud = Object.FindObjectOfType<GameHUD>();
        if (hud != null && GameObject.Find("GameSystems") == null)
        {
            GameObject systems = new GameObject("GameSystems");
            hud.transform.SetParent(systems.transform);
            PranikManager pm = Object.FindObjectOfType<PranikManager>();
            if (pm != null)
                pm.transform.SetParent(systems.transform);
        }
    }

    static void EnsureFrontHpHierarchy()
    {
        GameObject frontHpObj = GameObject.Find("FrontHP");
        Transform backHp = GameObject.Find("BackHP")?.transform;
        if (frontHpObj == null || backHp == null)
            return;

        if (frontHpObj.transform.parent != backHp)
            frontHpObj.transform.SetParent(backHp, false);
    }
}
