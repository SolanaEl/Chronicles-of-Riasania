using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveLoadController : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        GameSaveManager.ResetSessionState();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void BootstrapAfterSceneLoad()
    {
        if (SceneManager.GetActiveScene().name != "RiasaniaScene")
            return;

        GameSaveManager.ShouldLoadSaveOnStart();

        if (Object.FindObjectOfType<SaveLoadController>() != null)
            return;

        GameObject loaderObject = new GameObject("SaveLoadController");
        loaderObject.AddComponent<SaveLoadController>();
    }

    void Awake()
    {
        SavePlayerSpawn.EnsureExists();

        PlayerController player = Object.FindObjectOfType<PlayerController>();
        if (player == null)
            return;

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;
    }

    void Start()
    {
        StartCoroutine(SpawnWhenReady());
    }

    IEnumerator SpawnWhenReady()
    {
        Time.timeScale = 1f;

        PlayerController player = null;
        float timeout = 20f;

        while (timeout > 0f)
        {
            player = Object.FindObjectOfType<PlayerController>();
            if (player != null)
            {
                CharacterController controller = player.GetComponent<CharacterController>();
                if (controller != null)
                    controller.enabled = false;
            }

            bool worldReady = ForestRisGenerator.IsWorldReady
                || Object.FindObjectOfType<ForestRisGenerator>() == null;

            if (player != null && worldReady)
                break;

            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }

        yield return null;

        if (GameSaveManager.IsAwaitingSceneLoad)
        {
            GameSaveManager.TryLoadIntoScene();
            yield break;
        }

        if (player == null)
            player = Object.FindObjectOfType<PlayerController>();

        if (player != null)
            SavePlayerSpawn.EnsureExists().WarpPlayerToMapCenter(player);

        GameSaveManager.FinishAwaitingLoad();
    }
}
