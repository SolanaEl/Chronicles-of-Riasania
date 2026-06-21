using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadGame()
    {
        LoadNewGame();
    }

    public void LoadNewGame()
    {
        GameSaveManager.DeleteSave();
        GameSaveManager.SetLoadSaveOnNextScene(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene("RiasaniaScene");
    }

    public void LoadContinueGame()
    {
        if (!GameSaveManager.HasSave())
            return;

        string sceneName = GetContinueSceneName();

        GameSaveManager.SetLoadSaveOnNextScene(true);
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public static string GetContinueSceneName()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, "chronicles_save.json");
        if (!System.IO.File.Exists(path))
            return "RiasaniaScene";

        try
        {
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(System.IO.File.ReadAllText(path));
            return data != null && !string.IsNullOrEmpty(data.sceneName)
                ? data.sceneName
                : "RiasaniaScene";
        }
        catch (System.Exception e)
        {
            Debug.LogError("Ошибка чтения сохранения: " + e.Message);
            return "RiasaniaScene";
        }
    }

    public void LoadMainMenu()
    {
        GameSettings.EnsureMenuInputReady();
        SceneManager.LoadScene("MainMenu");
    }
}