using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class EnemySaveState
{
    public float posX;
    public float posY;
    public float posZ;
    public float rotY;
    public float health;
    public float maxHealth;
    public int damage;
}

[System.Serializable]
public class SpawnerSaveState
{
    public int currentWave;
    public bool waveInProgress;
    public EnemySaveState[] enemies;
}

[System.Serializable]
public class PranikPickupSaveState
{
    public float posX;
    public float posY;
    public float posZ;
}

[System.Serializable]
public class GameSaveData
{
    public string sceneName;
    public float posX;
    public float posY;
    public float posZ;
    public float rotY;
    public float cameraPitch;
    public float cameraLocalPosX;
    public float cameraLocalPosY;
    public float cameraLocalPosZ;
    public float health;
    public int pranikCount;
    public int killCount;
    public float mouseSensitivity;
    public float musicVolume;
    public SpawnerSaveState spawner;
    public PranikPickupSaveState[] pranikPickups;
    public int worldSeed;
}

public static class GameSaveManager
{
    const string HasSaveKey = "Chronicles.HasSave";
    const string LoadSaveKey = "Chronicles.LoadSave";
    const string SaveFileName = "chronicles_save.json";

    static bool awaitingSceneLoad;
    static bool saveLoadedThisScene;
    static int pendingWorldSeed;

    public static bool HasSave() => PlayerPrefs.GetInt(HasSaveKey, 0) == 1;
    public static bool IsAwaitingSceneLoad => awaitingSceneLoad;
    public static bool SaveLoadedThisScene => saveLoadedThisScene;

    public static void ResetSessionState()
    {
        awaitingSceneLoad = false;
        saveLoadedThisScene = false;
        pendingWorldSeed = 0;
    }

    public static void FinishAwaitingLoad()
    {
        awaitingSceneLoad = false;
        EnablePlayerController();
    }

    public static int ConsumeWorldSeedForGeneration()
    {
        int seed = pendingWorldSeed;
        pendingWorldSeed = 0;
        return seed;
    }

    public static void SetLoadSaveOnNextScene(bool value)
    {
        PlayerPrefs.SetInt(LoadSaveKey, value ? 1 : 0);
        awaitingSceneLoad = value;
        pendingWorldSeed = value ? ReadWorldSeedFromSave() : 0;
        PlayerPrefs.Save();
    }

    public static bool ShouldLoadSaveOnStart()
    {
        saveLoadedThisScene = false;

        bool load = PlayerPrefs.GetInt(LoadSaveKey, 0) == 1;
        PlayerPrefs.SetInt(LoadSaveKey, 0);
        PlayerPrefs.Save();
        awaitingSceneLoad = load && HasSave();

        if (awaitingSceneLoad && pendingWorldSeed == 0)
            pendingWorldSeed = ReadWorldSeedFromSave();

        return awaitingSceneLoad;
    }

    static int ReadWorldSeedFromSave()
    {
        if (!File.Exists(GetSavePath()))
            return 0;

        try
        {
            string json = File.ReadAllText(GetSavePath());
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);
            return data != null ? data.worldSeed : 0;
        }
        catch (System.Exception)
        {
            return 0;
        }
    }

    public static void SaveCurrentGame()
    {
        PlayerController player = Object.FindObjectOfType<PlayerController>();
        if (player == null)
            return;

        GameSaveData data = player.CreateSaveData();
        data.sceneName = SceneManager.GetActiveScene().name;

        if (PranikManager.Instance != null)
            data.pranikCount = PranikManager.Instance.PranikCount;

        KillCounter killCounter = Object.FindObjectOfType<KillCounter>();
        if (killCounter != null)
            data.killCount = killCounter.GetKillCount();

        data.mouseSensitivity = GameSettings.MouseSensitivityNormalized;
        data.musicVolume = GameSettings.MusicVolumeNormalized;

        EnemySpawner spawner = Object.FindObjectOfType<EnemySpawner>();
        if (spawner != null)
            data.spawner = spawner.CaptureSaveState();

        data.worldSeed = ForestRisGenerator.LastWorldSeed;

        data.pranikPickups = CapturePranikPickups();

        string path = GetSavePath();
        if (File.Exists(path))
            File.Delete(path);

        File.WriteAllText(path, JsonUtility.ToJson(data, true));

        PlayerPrefs.SetInt(HasSaveKey, 1);
        PlayerPrefs.Save();
    }

    public static bool TryLoadIntoScene()
    {
        if (saveLoadedThisScene)
            return true;

        Time.timeScale = 1f;

        if (!HasSave() || !File.Exists(GetSavePath()))
            return false;

        PlayerController player = null;
        bool playerDataApplied = false;

        try
        {
            string json = File.ReadAllText(GetSavePath());
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);
            if (data == null)
                return false;

            player = Object.FindObjectOfType<PlayerController>();
            if (player == null)
                return false;

            SavePlayerSpawn spawn = SavePlayerSpawn.EnsureExists();
            spawn.WarpPlayerFromSave(player, data);
            player.ApplySaveData(data);
            playerDataApplied = true;

            if (PranikManager.Instance != null)
                PranikManager.Instance.SetPranikCount(data.pranikCount);

            KillCounter killCounter = Object.FindObjectOfType<KillCounter>();
            if (killCounter != null)
                killCounter.SetKillCount(data.killCount);

            GameSettings.MouseSensitivityNormalized = data.mouseSensitivity;
            GameSettings.MusicVolumeNormalized = data.musicVolume;
            GameSettings.ApplyMouseSensitivityTo(player);

            RestorePranikPickups(data.pranikPickups);

            try
            {
                EnemySpawner spawner = Object.FindObjectOfType<EnemySpawner>();
                if (spawner != null && data.spawner != null)
                    spawner.ApplySaveState(data.spawner);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("Не удалось восстановить врагов из сохранения: " + ex.Message);
            }

            saveLoadedThisScene = true;
            return true;
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("Ошибка загрузки сохранения: " + ex.Message);
            if (playerDataApplied)
                saveLoadedThisScene = true;
            return playerDataApplied;
        }
        finally
        {
            FinishAwaitingLoad();
        }
    }

    static void EnablePlayerController(PlayerController player = null)
    {
        if (player == null)
            player = Object.FindObjectOfType<PlayerController>();

        if (player == null)
            return;

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = true;
    }

    static PranikPickupSaveState[] CapturePranikPickups()
    {
        PranikPickup[] pickups = Object.FindObjectsOfType<PranikPickup>();
        var saved = new System.Collections.Generic.List<PranikPickupSaveState>();

        foreach (PranikPickup pickup in pickups)
        {
            if (pickup == null || pickup.IsCollected)
                continue;

            Vector3 pos = pickup.transform.position;
            saved.Add(new PranikPickupSaveState
            {
                posX = pos.x,
                posY = pos.y,
                posZ = pos.z
            });
        }

        return saved.ToArray();
    }

    static void RestorePranikPickups(PranikPickupSaveState[] pickups)
    {
        PranikPickup[] existing = Object.FindObjectsOfType<PranikPickup>();
        foreach (PranikPickup pickup in existing)
        {
            if (pickup != null)
                Object.Destroy(pickup.gameObject);
        }

        if (pickups == null || pickups.Length == 0 || PranikManager.Instance == null)
            return;

        foreach (PranikPickupSaveState state in pickups)
            PranikManager.Instance.SpawnPickup(new Vector3(state.posX, state.posY, state.posZ));
    }

    public static void DeleteSave()
    {
        if (File.Exists(GetSavePath()))
            File.Delete(GetSavePath());

        PlayerPrefs.SetInt(HasSaveKey, 0);
        PlayerPrefs.Save();
        awaitingSceneLoad = false;
        saveLoadedThisScene = false;
        pendingWorldSeed = 0;
    }

    static string GetSavePath()
    {
        return Path.Combine(Application.persistentDataPath, SaveFileName);
    }
}