using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public partial class EnemySpawner
{
    void StartNextWave()
    {
        if (enemiesPerWave == null || enemiesPerWave.Length == 0)
            return;

        if (currentWave >= enemiesPerWave.Length)
            return;

        if (spawnWaveCoroutine != null)
        {
            StopCoroutine(spawnWaveCoroutine);
            spawnWaveCoroutine = null;
        }

        currentWave++;
        UpdateWaveUI();
        waveInProgress = true;
        spawnWaveCoroutine = StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        int count = enemiesPerWave[currentWave - 1];
        enemiesLeftToSpawn = count;

        for (int i = 0; i < count; i++)
        {
            Enemy enemy = SpawnEnemy();
            if (enemy != null)
                activeEnemies.Add(enemy);

            enemiesLeftToSpawn = count - i - 1;

            if (i < count - 1)
                yield return new WaitForSecondsRealtime(spawnInterval);
        }

        enemiesLeftToSpawn = 0;
        spawnWaveCoroutine = null;
    }

    Enemy SpawnEnemy()
    {
        if (spawnTemplate == null)
            return null;

        Vector3 spawnPos = FindValidSpawnPosition();
        GameObject newEnemy = Instantiate(spawnTemplate, spawnPos, Quaternion.identity);
        newEnemy.SetActive(true);
        Enemy enemyComp = newEnemy.GetComponent<Enemy>();

        if (enemyComp != null)
        {
            enemyComp.Initialize(playerTransform);
            enemyComp.SetWaveStats(currentWave, baseEnemyHealth, healthPerWave, baseEnemyDamage, damagePerWave);
            enemyComp.OnDeath += OnEnemyDied;
        }

        return enemyComp;
    }

    Vector3 FindValidSpawnPosition()
    {
        int maxAttempts = 40;

        for (int i = 0; i < maxAttempts; i++)
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float radius = Random.Range(minSpawnDistance, maxSpawnDistance);

            Vector3 spawnPos = playerTransform.position + new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius);

            if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 15f, NavMesh.AllAreas))
            {
                float distanceToPlayer = Vector3.Distance(hit.position, playerTransform.position);
                if (distanceToPlayer >= minSpawnDistance)
                    return hit.position;
            }
        }

        Vector3 fallbackDir = Random.onUnitSphere;
        fallbackDir.y = 0f;
        fallbackDir.Normalize();
        Vector3 fallbackPos = playerTransform.position + fallbackDir * minSpawnDistance;

        if (NavMesh.SamplePosition(fallbackPos, out NavMeshHit fallbackHit, 25f, NavMesh.AllAreas))
            return fallbackHit.position;

        return playerTransform.position + fallbackDir * minSpawnDistance;
    }

    void OnEnemyDied(Enemy deadEnemy)
    {
        activeEnemies.Remove(deadEnemy);

        if (activeEnemies.Count > 0 || enemiesLeftToSpawn > 0)
            return;

        waveInProgress = false;
        AchievementBookProgress.UnlockWave(currentWave);

        if (currentWave >= enemiesPerWave.Length)
        {
            StartCoroutine(VictorySequence());
        }
        else
            StartCoroutine(WaveBreakWithUpgrades());
    }

    IEnumerator WaveBreakWithUpgrades()
    {
        bool showUpgrade = currentWave == 1 || currentWave == 2;

        if (showUpgrade)
        {
            yield return new WaitForSeconds(upgradeChoiceDelay);

            WaveUpgradeManager manager = WaveUpgradeManager.EnsureInstance();
            if (manager != null)
                yield return manager.PresentUpgradesForWave(currentWave);
        }
        else
        {
            yield return new WaitForSeconds(waveBreakTime);
        }

        StartNextWave();
    }

    IEnumerator VictorySequence()
    {
        yield return new WaitForSeconds(waveBreakTime);

        if (PlayerController.Instance != null)
            PlayerController.Instance.ShowVictoryScreen();
    }

    void UpdateWaveUI()
    {
        if (GameHUD.Instance != null)
            GameHUD.Instance.SetWave(currentWave);
    }

    void OnDrawGizmosSelected()
    {
        if (playerTransform == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(playerTransform.position, minSpawnDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(playerTransform.position, maxSpawnDistance);
    }
}
