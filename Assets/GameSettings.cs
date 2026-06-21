using UnityEngine;
using UnityEngine.SceneManagement;

public static partial class GameSettings
{
    const string MouseSensitivityKey = "Chronicles.MouseSensitivity";
    const string MusicVolumeKey = "Chronicles.MusicVolume";
    const string GameSceneName = "RiasaniaScene";
    const string MainMenuSceneName = "MainMenu";

    const float DefaultNormalized = 0.5f;
    const float MinMouseSensitivity = 0.5f;
    const float MaxMouseSensitivity = 3.5f;
    const float MasterVolumeAtFullDb = -4f;

    public static float MasterVolumeAtFull => Mathf.Pow(10f, MasterVolumeAtFullDb / 20f);

    public static float GetOutputVolume(float normalizedVolume)
    {
        return MasterVolumeAtFull * Mathf.Clamp01(normalizedVolume);
    }

    static float sessionMouse = DefaultNormalized;
    static float sessionMusic = DefaultNormalized;
    static bool persistWhileInGame;
    static bool initialized;

    public static float MouseSensitivityNormalized
    {
        get => sessionMouse;
        set
        {
            sessionMouse = Mathf.Clamp01(value);
            if (persistWhileInGame)
                SaveMouseToDisk();

            ApplyMouseSensitivityInLoadedGame();
        }
    }

    public static float MusicVolumeNormalized
    {
        get => sessionMusic;
        set
        {
            sessionMusic = Mathf.Clamp01(value);
            if (persistWhileInGame)
                SaveMusicToDisk();

            ApplyMusicVolume();
        }
    }

    public static float GetMouseSensitivity()
    {
        return Mathf.Lerp(MinMouseSensitivity, MaxMouseSensitivity, sessionMouse);
    }

    public static void ApplyMouseSensitivityTo(PlayerController player)
    {
        if (player != null)
            player.SetMouseSensitivity(GetMouseSensitivity());
    }

    public static void ApplyMouseSensitivityInLoadedGame()
    {
        if (SceneManager.GetActiveScene().name != GameSceneName)
            return;

        ApplyMouseSensitivityTo(Object.FindObjectOfType<PlayerController>());
    }

    public static void ApplyMusicVolume()
    {
        float outputVolume = GetOutputVolume(sessionMusic);
        AudioListener.volume = outputVolume;
        GameMusic.ApplyMusicVolume(1f);
    }

    public static void ResetToDefaults()
    {
        sessionMouse = DefaultNormalized;
        sessionMusic = DefaultNormalized;
        persistWhileInGame = false;

        PlayerPrefs.DeleteKey(MouseSensitivityKey);
        PlayerPrefs.DeleteKey(MusicVolumeKey);
        PlayerPrefs.Save();

        ApplyMusicVolume();
    }
}
