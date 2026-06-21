using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameplayPauseBootstrap
{
    const string GameSceneName = "RiasaniaScene";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OnSceneLoaded()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != GameSceneName)
            return;

        EnsurePauseController();
    }

    public static void EnsurePauseController()
    {
        GameObject systems = GameObject.Find("GameSystems");
        if (systems == null)
            systems = new GameObject("GameSystems");

        if (Object.FindObjectOfType<PauseMenuController>() == null)
            systems.AddComponent<PauseMenuController>();

        WaveUpgradeManager.EnsureInstance();
    }
}
