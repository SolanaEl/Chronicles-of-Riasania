using UnityEngine;
using System.Collections;

public partial class Enemy
{
    void Update()
    {
        if (isDead || playerTarget == null)
            return;

        float distance = Vector3.Distance(transform.position, playerTarget.position);

        if (distance <= attackRange)
        {
            if (agent != null)
                agent.isStopped = true;

            if (animator != null && !isAttacking)
            {
                isAttacking = true;
                animator.SetBool("IsWalking", false);
                animator.SetTrigger("Attack");
            }

            TryAttack();
        }
        else
        {
            isAttacking = false;

            bool canMove = agent != null && agent.isActiveAndEnabled;
            if (canMove && !agent.isOnNavMesh)
                canMove = TryPlaceOnNavMesh();

            if (canMove)
            {
                agent.isStopped = false;
                UpdateChaseDestination();

                if (animator != null)
                    animator.SetBool("IsWalking", agent.velocity.sqrMagnitude > 0.05f || agent.pathPending);
            }
            else if (animator != null)
            {
                animator.SetBool("IsWalking", false);
            }
        }

        if (healthBar != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);
            if (distanceToPlayer < 150f)
                healthBar.Show();
            else
                healthBar.Hide();
        }

        RotateTowardsPlayer();
    }

    void RotateTowardsPlayer()
    {
        if (playerTarget == null)
            return;

        Vector3 direction = playerTarget.position - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            targetRotation *= Quaternion.Euler(0, 90f, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
    }

    void TryAttack()
    {
        if (Time.time < lastAttackTime + attackCooldown)
            return;

        lastAttackTime = Time.time;

        if (playerTarget != null)
            playerTarget.SendMessage("TakeDamage", currentDamage, SendMessageOptions.DontRequireReceiver);
    }

    public void TakeDamage(float amount)
    {
        if (isDead)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0f);
        RefreshHealthBar();

        if (currentHealth > 0f)
        {
            if (animator != null)
                animator.SetTrigger("GetHit");
        }
        else
        {
            Die();
        }
    }

    void RefreshHealthBar()
    {
        if (healthBar == null)
            return;

        healthBar.SetMaxHealth(maxHealth);
        healthBar.UpdateHealth(currentHealth);
        healthBar.Show();
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (agent != null)
            agent.enabled = false;

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
            animator.SetTrigger("Die");
        }

        if (healthBar != null)
            healthBar.Hide();

        KillCounter counter = FindObjectOfType<KillCounter>();
        if (counter != null)
            counter.AddKill();

        Vector3 dropPosition = transform.position + Vector3.up * 0.5f;
        if (PranikManager.Instance != null)
            PranikManager.Instance.SpawnPickup(dropPosition);

        OnDeath?.Invoke(this);
        StartCoroutine(SinkUnderGround());
    }

    IEnumerator SinkUnderGround()
    {
        yield return new WaitForSeconds(2f);

        float sinkDuration = 1.5f;
        float sinkSpeed = 3f;
        float timer = 0f;

        while (timer < sinkDuration)
        {
            transform.Translate(Vector3.down * sinkSpeed * Time.deltaTime, Space.World);
            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}
