using UnityEngine;
using UnityEngine.AI;

public partial class Enemy
{
    public EnemySaveState CaptureSaveState()
    {
        Vector3 pos = transform.position;
        if (agent != null && NavMesh.SamplePosition(pos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            pos = hit.position;

        return new EnemySaveState
        {
            posX = pos.x,
            posY = pos.y,
            posZ = pos.z,
            rotY = transform.eulerAngles.y,
            health = currentHealth,
            maxHealth = maxHealth,
            damage = currentDamage
        };
    }

    public void ApplySaveState(EnemySaveState state)
    {
        if (state == null)
            return;

        saveStateApplied = true;
        pendingSaveState = state;
    }

    void ApplyPendingSaveState(EnemySaveState state)
    {
        currentHealth = Mathf.Clamp(state.health, 0f, state.maxHealth);
        maxHealth = state.maxHealth;
        currentDamage = state.damage;
        isDead = false;
        isAttacking = false;

        Vector3 pos = ResolveNavMeshPosition(state.posX, state.posY, state.posZ);

        if (agent != null)
        {
            agent.enabled = true;
            agent.isStopped = false;
            agent.Warp(pos);
        }

        transform.position = pos;
        transform.rotation = Quaternion.Euler(0f, state.rotY, 0f);

        if (animator != null)
        {
            animator.SetBool("IsWalking", true);
            animator.ResetTrigger("Die");
            animator.ResetTrigger("Attack");
            animator.ResetTrigger("GetHit");
        }

        RefreshHealthBar();
    }

    public static Vector3 ResolveNavMeshPosition(float x, float y, float z)
    {
        Vector3 pos = new Vector3(x, y, z);

        if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            return hit.position;

        Vector3 elevated = new Vector3(x, y + 50f, z);
        if (NavMesh.SamplePosition(elevated, out hit, 120f, NavMesh.AllAreas))
            return hit.position;

        if (Physics.Raycast(new Vector3(x, y + 100f, z), Vector3.down, out RaycastHit groundHit, 250f, ~0, QueryTriggerInteraction.Ignore))
            return groundHit.point;

        return pos;
    }
}
