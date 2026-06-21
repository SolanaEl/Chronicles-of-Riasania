using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class AchievementBookProgress
{
    const string LegacyUnlockedBooksKey = "Chronicles.UnlockedBooks";
    const int BookCount = 3;

    static readonly Color LockedColor = new Color(0.45f, 0.45f, 0.45f, 1f);
    static readonly Color UnlockedColor = Color.white;

    static int sessionMask;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ResetOnSceneLoad()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name == "MainMenu" || scene.name == "RiasaniaScene")
            ResetSession();
    }

    public static void ResetSession()
    {
        sessionMask = 0;

        if (PlayerPrefs.HasKey(LegacyUnlockedBooksKey))
        {
            PlayerPrefs.DeleteKey(LegacyUnlockedBooksKey);
            PlayerPrefs.Save();
        }
    }

    public static bool IsBookUnlocked(int bookIndex)
    {
        if (bookIndex < 0 || bookIndex >= BookCount)
            return false;

        return (sessionMask & (1 << bookIndex)) != 0;
    }

    public static void UnlockWave(int waveNumber)
    {
        if (waveNumber < 1 || waveNumber > BookCount)
            return;

        int bit = 1 << (waveNumber - 1);
        if ((sessionMask & bit) != 0)
            return;

        sessionMask |= bit;
    }

    public static int GetUnlockedMask()
    {
        return sessionMask;
    }

    public static void SyncFromSpawner(int currentWave, bool waveInProgress, int activeEnemyCount)
    {
        if (currentWave <= 0)
            return;

        for (int wave = 1; wave < currentWave; wave++)
            UnlockWave(wave);

        if (!waveInProgress && activeEnemyCount == 0)
            UnlockWave(currentWave);
    }

    public static void ApplyVisuals(Button[] bookButtons)
    {
        if (bookButtons == null)
            return;

        for (int i = 0; i < bookButtons.Length; i++)
            ApplyVisual(bookButtons[i], i);
    }

    public static void ApplyVisual(Button bookButton, int bookIndex)
    {
        if (bookButton == null)
            return;

        bool unlocked = IsBookUnlocked(bookIndex);
        bookButton.interactable = unlocked;

        ColorBlock colors = bookButton.colors;
        colors.disabledColor = LockedColor;
        colors.normalColor = UnlockedColor;
        bookButton.colors = colors;

        Image image = bookButton.targetGraphic as Image;
        if (image == null)
            image = bookButton.GetComponent<Image>();

        if (image != null)
            image.color = UnlockedColor;
    }
}
