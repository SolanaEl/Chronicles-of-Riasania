using UnityEngine;
using UnityEngine.SceneManagement;

public static partial class GameSettings
{
    static void BeginGameplayPersistence()
    {
        persistWhileInGame = true;
        LoadFromDiskIntoSession();
        SaveMouseToDisk();
        SaveMusicToDisk();
        ApplyMusicVolume();
        ApplyMouseSensitivityInLoadedGame();
    }

    static void EndGameplayPersistence()
    {
        persistWhileInGame = false;
    }

    static void LoadFromDiskIntoSession()
    {
        if (PlayerPrefs.HasKey(MouseSensitivityKey))
            sessionMouse = PlayerPrefs.GetFloat(MouseSensitivityKey, DefaultNormalized);

        if (PlayerPrefs.HasKey(MusicVolumeKey))
            sessionMusic = PlayerPrefs.GetFloat(MusicVolumeKey, DefaultNormalized);
    }

    static void SaveMouseToDisk()
    {
        PlayerPrefs.SetFloat(MouseSensitivityKey, sessionMouse);
        PlayerPrefs.Save();
    }

    static void SaveMusicToDisk()
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, sessionMusic);
        PlayerPrefs.Save();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (initialized)
            return;

        initialized = true;
        Application.quitting += OnApplicationQuitting;
        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyForScene(SceneManager.GetActiveScene());
    }

    static void OnApplicationQuitting()
    {
        ResetToDefaults();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyForScene(scene);
    }

    static void ApplyForScene(Scene scene)
    {
        if (scene.name == GameSceneName)
        {
            BeginGameplayPersistence();
            return;
        }

        if (scene.name == MainMenuSceneName)
        {
            EndGameplayPersistence();
            ApplyMusicVolume();
            EnsureMenuInputReady();
        }
    }

    public static void EnsureMenuInputReady()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
