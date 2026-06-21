using UnityEngine;
using System.Collections;

public class SaveGameLoader : MonoBehaviour
{
    void Awake()
    {
        if (GameSaveManager.ShouldLoadSaveOnStart())
            StartCoroutine(DelayedLoad());
    }

    IEnumerator DelayedLoad()
    {
        yield return null;
        GameSaveManager.TryLoadIntoScene();
    }
}
