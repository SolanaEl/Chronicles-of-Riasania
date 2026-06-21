using UnityEngine;
using System.Collections;

public partial class EnemySpawner
{
    IEnumerator BeginWhenWorldReady()
    {
        yield return WaitForWorldReady();
        StartNextWave();
    }

    static IEnumerator WaitForWorldReady()
    {
        float timeout = 10f;
        while (timeout > 0f)
        {
            if (ForestRisGenerator.IsWorldReady)
                break;

            if (UnityEngine.Object.FindObjectOfType<ForestRisGenerator>() == null)
                break;

            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }

        yield return null;
    }

    IEnumerator BeginAfterSaveLoad()
    {
        float timeout = 20f;
        while (GameSaveManager.IsAwaitingSceneLoad && timeout > 0f)
        {
            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }

        if (GameSaveManager.SaveLoadedThisScene)
            yield break;

        yield return WaitForWorldReady();

        if (activeEnemies.Count == 0 && !waveInProgress)
            StartNextWave();
    }
}
