using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public static class GameMusic
{
    const string MainMenuSceneName = "MainMenu";
    const string GameSceneName = "RiasaniaScene";

    static AudioSource musicSource;
    static AudioSource sfxSource;
    static AudioSource runSource;
    static AudioClip mainMenuClip;
    static AudioClip battleClip;
    static AudioClip shotClip;
    static AudioClip runClip;
    static bool initialized;

    const float RunVolumeDb = -4f;
    static readonly float RunVolumeLinear = Mathf.Pow(10f, RunVolumeDb / 20f);

    public static void PlayShot()
    {
        EnsureInitialized();

        if (shotClip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(shotClip, 1f);
    }

    public static void SetRunActive(bool active)
    {
        EnsureInitialized();

        if (runClip == null || runSource == null)
            return;

        if (active)
        {
            if (runSource.clip != runClip)
                runSource.clip = runClip;

            runSource.volume = RunVolumeLinear;

            if (!runSource.isPlaying)
                runSource.Play();
        }
        else if (runSource.isPlaying)
        {
            runSource.Stop();
        }
    }

    public static void ApplyMusicVolume(float normalizedVolume)
    {
        EnsureInitialized();

        if (musicSource != null)
            musicSource.volume = Mathf.Clamp01(normalizedVolume);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        if (initialized)
            return;

        initialized = true;
        LoadClips();
        EnsureSources();
        SceneManager.sceneLoaded += OnSceneLoaded;
        PlayForScene(SceneManager.GetActiveScene());
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayForScene(scene);
    }

    static void EnsureInitialized()
    {
        if (!initialized)
            Bootstrap();
    }

    static void LoadClips()
    {
        mainMenuClip = LoadClip("MainMenuTheme");
        battleClip = LoadClip("BattleTheme");
        shotClip = LoadClip("Shot");
        runClip = LoadClip("RunMus");
    }

    static AudioClip LoadClip(string clipName)
    {
        AudioClip clip = Resources.Load<AudioClip>($"Music/{clipName}");
        if (clip != null)
            return clip;

#if UNITY_EDITOR
        return AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Music/{clipName}.ogg");
#else
        return null;
#endif
    }

    static void EnsureSources()
    {
        if (musicSource != null && sfxSource != null && runSource != null)
            return;

        GameObject root = new GameObject("GameMusic");
        Object.DontDestroyOnLoad(root);

        musicSource = root.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f;

        sfxSource = root.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        runSource = root.AddComponent<AudioSource>();
        runSource.loop = true;
        runSource.playOnAwake = false;
        runSource.spatialBlend = 0f;
        runSource.volume = RunVolumeLinear;
    }

    static void PlayForScene(Scene scene)
    {
        EnsureInitialized();

        AudioClip clip = null;
        if (scene.name == MainMenuSceneName)
            clip = mainMenuClip;
        else if (scene.name == GameSceneName)
            clip = battleClip;

        if (clip == null)
        {
            if (musicSource != null && musicSource.isPlaying)
                musicSource.Stop();

            return;
        }

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.clip = clip;
        musicSource.Play();
    }
}
