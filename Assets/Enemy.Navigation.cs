using UnityEngine;
using UnityEngine.AI;

public partial class Enemy
{
    void ConfigureAgent()
    {
        if (agent == null)
            return;

        agent.updateRotation = false;
        agent.updatePosition = true;
        agent.stoppingDistance = attackRange;
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
        agent.autoRepath = true;

        if (agent.speed <= 0.01f)
            agent.speed = UnityEngine.Random.Range(minSpeed, maxSpeed);
    }

    void BindHealthBarTarget()
    {
        if (healthBar == null)
            return;

        HealthBarFollow followScript = healthBar.GetComponent<HealthBarFollow>();
        if (followScript != null)
            followScript.SetTarget(transform);

        Canvas canvas = healthBar.GetComponentInParent<Canvas>();
        if (canvas == null || canvas.renderMode != RenderMode.WorldSpace)
            return;

        Camera uiCamera = WorldUiCameraProvider.GetCamera();
        if (uiCamera != null)
            canvas.worldCamera = uiCamera;

        if (canvas.GetComponent<WorldSpaceCanvasBinder>() == null)
            canvas.gameObject.AddComponent<WorldSpaceCanvasBinder>();
    }

    public void ForceResumeNavigation()
    {
        if (isDead)
            return;

        EnsurePlayerTarget();
        ConfigureAgent();
        ResumeNavigation();
    }

    void EnsurePlayerTarget()
    {
        if (playerTarget != null)
            return;

        playerTarget = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (playerTarget == null)
            playerTarget = GameObject.Find("player")?.transform;
    }

    bool TryPlaceOnNavMesh()
    {
        if (agent == null || !agent.isActiveAndEnabled)
            return false;

        if (agent.isOnNavMesh)
            return true;

        Vector3 pos = ResolveNavMeshPosition(transform.position.x, transform.position.y, transform.position.z);
        if (!agent.Warp(pos))
            return false;

        transform.position = pos;
        return agent.isOnNavMesh;
    }

    void ResumeNavigation()
    {
        if (agent == null)
            return;

        EnsurePlayerTarget();

        if (!TryPlaceOnNavMesh() || playerTarget == null)
            return;

        agent.isStopped = false;
        agent.ResetPath();
        UpdateChaseDestination(true);
    }

    bool TryGetPlayerNavMeshPosition(out Vector3 destination)
    {
        destination = Vector3.zero;

        if (playerTarget == null)
            return false;

        Vector3 playerPos = playerTarget.position;

        if (NavMesh.SamplePosition(playerPos, out NavMeshHit hit, navSampleRadius, NavMesh.AllAreas))
        {
            destination = hit.position;
            return true;
        }

        Vector3 elevated = playerPos + Vector3.up * 40f;
        if (NavMesh.SamplePosition(elevated, out hit, navSampleRadius * 2f, NavMesh.AllAreas))
        {
            destination = hit.position;
            return true;
        }

        return false;
    }

    void UpdateChaseDestination(bool force = false)
    {
        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return;

        if (!TryGetPlayerNavMeshPosition(out Vector3 destination))
            return;

        if (!force)
        {
            float moved = Vector3.Distance(destination, lastChaseDestination);
            bool pathBroken = !agent.hasPath
                || agent.pathStatus == NavMeshPathStatus.PathInvalid
                || (agent.pathStatus == NavMeshPathStatus.PathPartial && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f);

            if (moved < destinationUpdateDistance && !pathBroken)
                return;
        }

        lastChaseDestination = destination;
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void Initialize(Transform player)
    {
        playerTarget = player;
    }

    public void SetWaveStats(int wave, int baseHealth, int healthBonusPerWave, int baseDamage, int damageBonusPerWave)
    {
        int waveIndex = Mathf.Max(1, wave);
        float health = baseHealth + healthBonusPerWave * (waveIndex - 1);
        currentDamage = baseDamage + damageBonusPerWave * (waveIndex - 1);
        currentHealth = health;
        maxHealth = health;
        RefreshHealthBar();
    }
}
