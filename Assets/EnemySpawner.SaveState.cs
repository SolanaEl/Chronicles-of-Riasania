using UnityEngine;
using System.Collections;

public partial class EnemySpawner
{
    public SpawnerSaveState CaptureSaveState()
    {
        var states = new System.Collections.Generic.List<EnemySaveState>();

        activeEnemies.RemoveAll(enemy => enemy == null);

        foreach (Enemy enemy in activeEnemies)
        {
            if (!enemy.IsDead)
                states.Add(enemy.CaptureSaveState());
        }

        return new SpawnerSaveState
        {
            currentWave = currentWave,
            waveInProgress = waveInProgress || states.Count > 0,
            enemies = states.ToArray()
        };
    }

    public void ApplySaveState(SpawnerSaveState state)
    {
        if (state == null)
            return;

        EnsurePlayerReference();

        StopAllCoroutines();
        spawnWaveCoroutine = null;
        enemiesLeftToSpawn = 0;
        ClearAllEnemies();

        currentWave = Mathf.Max(0, state.currentWave);
        waveInProgress = state.waveInProgress || (state.enemies != null && state.enemies.Length > 0);
        UpdateWaveUI();

        if (state.enemies != null)
        {
            foreach (EnemySaveState enemyState in state.enemies)
                SpawnFromSave(enemyState);
        }

        if (activeEnemies.Count == 0)
        {
            waveInProgress = false;

            if (currentWave >= enemiesPerWave.Length)
                StartCoroutine(VictorySequence());
            else if (currentWave > 0)
                StartCoroutine(WaveBreakWithUpgrades());
        }

        AchievementBookProgress.SyncFromSpawner(currentWave, waveInProgress, activeEnemies.Count);
        StartCoroutine(RefreshLoadedEnemiesNextFrame());
    }

    void EnsurePlayerReference()
    {
        if (playerTransform != null)
            return;

        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (playerTransform == null)
            playerTransform = GameObject.Find("player")?.transform;
    }

    IEnumerator RefreshLoadedEnemiesNextFrame()
    {
        yield return null;

        foreach (Enemy enemy in activeEnemies)
        {
            if (enemy != null)
                enemy.ForceResumeNavigation();
        }
    }

    void ClearAllEnemies()
    {
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = activeEnemies[i];
            if (enemy == null || enemy.gameObject == enemyPrefab || enemy.gameObject == spawnTemplate)
                continue;

            Destroy(enemy.gameObject);
        }

        activeEnemies.Clear();
    }

    Enemy SpawnFromSave(EnemySaveState state)
    {
        EnsurePlayerReference();

        if (spawnTemplate == null || playerTransform == null || state == null)
            return null;

        Vector3 spawnPos = Enemy.ResolveNavMeshPosition(state.posX, state.posY, state.posZ);
        GameObject newEnemy = Instantiate(
            spawnTemplate,
            spawnPos,
            Quaternion.Euler(0f, state.rotY, 0f));
        newEnemy.SetActive(true);
        Enemy enemyComp = newEnemy.GetComponent<Enemy>();

        if (enemyComp != null)
        {
            enemyComp.Initialize(playerTransform);
            enemyComp.ApplySaveState(state);
            enemyComp.OnDeath += OnEnemyDied;
            activeEnemies.Add(enemyComp);
        }

        return enemyComp;
    }
}
